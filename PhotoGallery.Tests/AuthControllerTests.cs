using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Moq;
using PhotoGallery.Api.Controllers;
using PhotoGallery.Application.DTOs.Auth;
using PhotoGallery.Application.Interfaces;
using PhotoGallery.Infrastructure.Identity;
using Xunit;

namespace PhotoGallery.Tests;

public class AuthControllerTests
{
    private static Mock<UserManager<AppUser>> MockUserManager()
    {
        var store = new Mock<IUserStore<AppUser>>();
        return new Mock<UserManager<AppUser>>(store.Object, null!, null!, null!, null!, null!, null!, null!, null!);
    }

    private static Mock<SignInManager<AppUser>> MockSignInManager(Mock<UserManager<AppUser>> userManager)
    {
        return new Mock<SignInManager<AppUser>>(
            userManager.Object,
            new Mock<IHttpContextAccessor>().Object,
            new Mock<IUserClaimsPrincipalFactory<AppUser>>().Object,
            null!, null!, null!, null!);
    }

    [Fact]
    public async Task Register_NewUser_ReturnsOkWithToken()
    {
        var userManager = MockUserManager();
        var signInManager = MockSignInManager(userManager);
        var tokenService = new Mock<ITokenService>();

        var request = new RegisterRequest { Email = "new@test.com", Password = "pass1234" };

        userManager.Setup(x => x.FindByEmailAsync(request.Email))
            .ReturnsAsync((AppUser?)null);

        userManager.Setup(x => x.CreateAsync(It.IsAny<AppUser>(), request.Password))
            .ReturnsAsync(IdentityResult.Success);

        userManager.Setup(x => x.AddToRoleAsync(It.IsAny<AppUser>(), "User"))
            .ReturnsAsync(IdentityResult.Success);

        userManager.Setup(x => x.GetRolesAsync(It.IsAny<AppUser>()))
            .ReturnsAsync(new List<string> { "User" });

        tokenService.Setup(x => x.CreateToken(It.IsAny<string>(), "new@test.com", It.IsAny<IList<string>>()))
            .Returns("fake-jwt-token");

        var controller = new AuthController(userManager.Object, signInManager.Object, tokenService.Object);

        var result = await controller.Register(request);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var response = Assert.IsType<AuthResponse>(ok.Value);
        Assert.Equal("fake-jwt-token", response.Token);
        Assert.Equal("new@test.com", response.Email);
        Assert.Equal("User", response.Role);
    }

    [Fact]
    public async Task Register_ExistingEmail_ReturnsBadRequest()
    {
        var userManager = MockUserManager();
        var signInManager = MockSignInManager(userManager);
        var tokenService = new Mock<ITokenService>();

        userManager.Setup(x => x.FindByEmailAsync("exists@test.com"))
            .ReturnsAsync(new AppUser { Email = "exists@test.com" });

        var controller = new AuthController(userManager.Object, signInManager.Object, tokenService.Object);
        var request = new RegisterRequest { Email = "exists@test.com", Password = "pass1234" };

        var result = await controller.Register(request);

        Assert.IsType<BadRequestObjectResult>(result.Result);
    }

    [Fact]
    public async Task Register_WeakPassword_ReturnsBadRequest()
    {
        var userManager = MockUserManager();
        var signInManager = MockSignInManager(userManager);
        var tokenService = new Mock<ITokenService>();

        userManager.Setup(x => x.FindByEmailAsync("new@test.com"))
            .ReturnsAsync((AppUser?)null);

        userManager.Setup(x => x.CreateAsync(It.IsAny<AppUser>(), "x"))
            .ReturnsAsync(IdentityResult.Failed(new IdentityError { Description = "Password too short" }));

        var controller = new AuthController(userManager.Object, signInManager.Object, tokenService.Object);
        var request = new RegisterRequest { Email = "new@test.com", Password = "x" };

        var result = await controller.Register(request);

        Assert.IsType<BadRequestObjectResult>(result.Result);
    }

    [Fact]
    public async Task Login_ValidCredentials_ReturnsOkWithToken()
    {
        var userManager = MockUserManager();
        var signInManager = MockSignInManager(userManager);
        var tokenService = new Mock<ITokenService>();

        var user = new AppUser { Id = "user-1", Email = "test@test.com", UserName = "test@test.com" };

        userManager.Setup(x => x.FindByEmailAsync("test@test.com"))
            .ReturnsAsync(user);

        signInManager.Setup(x => x.CheckPasswordSignInAsync(user, "pass1234", false))
            .ReturnsAsync(Microsoft.AspNetCore.Identity.SignInResult.Success);

        userManager.Setup(x => x.GetRolesAsync(user))
            .ReturnsAsync(new List<string> { "User" });

        tokenService.Setup(x => x.CreateToken("user-1", "test@test.com", It.IsAny<IList<string>>()))
            .Returns("login-jwt-token");

        var controller = new AuthController(userManager.Object, signInManager.Object, tokenService.Object);
        var request = new LoginRequest { Email = "test@test.com", Password = "pass1234" };

        var result = await controller.Login(request);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var response = Assert.IsType<AuthResponse>(ok.Value);
        Assert.Equal("login-jwt-token", response.Token);
        Assert.Equal("test@test.com", response.Email);
    }

    [Fact]
    public async Task Login_WrongEmail_ReturnsUnauthorized()
    {
        var userManager = MockUserManager();
        var signInManager = MockSignInManager(userManager);
        var tokenService = new Mock<ITokenService>();

        userManager.Setup(x => x.FindByEmailAsync("nobody@test.com"))
            .ReturnsAsync((AppUser?)null);

        var controller = new AuthController(userManager.Object, signInManager.Object, tokenService.Object);
        var request = new LoginRequest { Email = "nobody@test.com", Password = "pass" };

        var result = await controller.Login(request);

        Assert.IsType<UnauthorizedObjectResult>(result.Result);
    }

    [Fact]
    public async Task Login_WrongPassword_ReturnsUnauthorized()
    {
        var userManager = MockUserManager();
        var signInManager = MockSignInManager(userManager);
        var tokenService = new Mock<ITokenService>();

        var user = new AppUser { Id = "user-1", Email = "test@test.com" };

        userManager.Setup(x => x.FindByEmailAsync("test@test.com"))
            .ReturnsAsync(user);

        signInManager.Setup(x => x.CheckPasswordSignInAsync(user, "wrong", false))
            .ReturnsAsync(Microsoft.AspNetCore.Identity.SignInResult.Failed);

        var controller = new AuthController(userManager.Object, signInManager.Object, tokenService.Object);
        var request = new LoginRequest { Email = "test@test.com", Password = "wrong" };

        var result = await controller.Login(request);

        Assert.IsType<UnauthorizedObjectResult>(result.Result);
    }
}
