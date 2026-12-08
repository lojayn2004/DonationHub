using static RestAssured.Dsl;

namespace DontaionHub.IntegrationTests;

[Collection("Api")]
public class CampaignWorkflowTests
{
    private readonly KestrelWebApplicationFactory _factory;

    public CampaignWorkflowTests(KestrelWebApplicationFactory factory)
    {
        _factory = factory;
        _ = factory.CreateClient();
    }

    [Fact]
    public void Admin_CreatesCategoryAndCampaign_ThenGetsCampaign()
    {
        var token = LoginAsAdmin();
        var categoryId = CreateCategory(token);
        var campaignId = CreateCampaign(token, categoryId);

        // Todo: enhance yto get both in one time
        var returnedCampaignId = (string)Given()
            
            .When()
            .Get($"{_factory.BaseUrl}/api/v1/campaign/{campaignId}")
            .Then()
            .StatusCode(200)
            .Extract().Body("$.id");

        var returnedCategoryId = (string)Given()
            .When()
            .Get($"{_factory.BaseUrl}/api/v1/campaign/{campaignId}")
            .Then()
            .StatusCode(200)
            .Extract().Body("$.categoryId");

        Assert.Equal(campaignId, Guid.Parse(returnedCampaignId));
        Assert.Equal(categoryId, Guid.Parse(returnedCategoryId));
    }

    [Fact]
    public void Admin_CreatesDonationAndMarksItSucceeded_UpdatesCampaignAndDonation()
    {
        var token = LoginAsAdmin();
        var categoryId = CreateCategory(token);
        const decimal donationAmount = 100m;
        var campaignId = CreateCampaign(token, categoryId, donationAmount);
        var donationId = (string)Given()
            .Header("Authorization", $"Bearer {token}")
            .ContentType("application/json")
            .Body(new { amount = donationAmount })
            .When()
            .Post($"{_factory.BaseUrl}/api/v1/campaign/{campaignId}/donations")
            .Then()
            .StatusCode(201)
            .Extract().Body("$.id");

        var pendingStatus = (string)Given()
            .Header("Authorization", $"Bearer {token}")
            .When()
            .Get($"{_factory.BaseUrl}/api/v1/donations/{donationId}")
            .Then()
            .StatusCode(200)
            .Extract().Body("$.status");
        Assert.Equal("PENDING", pendingStatus);
        var donationAmountReturned = Convert.ToDecimal(Given()
            .Header("Authorization", $"Bearer {token}")
            .When()
            .Get($"{_factory.BaseUrl}/api/v1/donations/{donationId}")
            .Then()
            .StatusCode(200)
            .Extract().Body("$.amount"));
        Assert.Equal(donationAmount, donationAmountReturned);

        Given()
            .Header("Authorization", $"Bearer {token}")
            .When()
            .Post($"{_factory.BaseUrl}/api/v1/admin/donations/{donationId}/mark-succeeded")
            .Then()
            .StatusCode(200);

        var succeededStatus = (string)Given()
            .Header("Authorization", $"Bearer {token}")
            .When()
            .Get($"{_factory.BaseUrl}/api/v1/donations/{donationId}")
            .Then()
            .StatusCode(200)
            .Extract().Body("$.status");
        Assert.Equal("SUCCEEDED", succeededStatus);

        var completedAt = Given()
            .Header("Authorization", $"Bearer {token}")
            .When()
            .Get($"{_factory.BaseUrl}/api/v1/donations/{donationId}")
            .Then()
            .StatusCode(200)
            .Extract().Body("$.completedAt");
        Assert.NotNull(completedAt);

        var raisedAmount = Convert.ToDecimal(Given()
            .When()
            .Get($"{_factory.BaseUrl}/api/v1/campaign/{campaignId}")
            .Then()
            .StatusCode(200)
            .Extract().Body("$.raisedAmount"));
        var campaignStatus = (string)Given()
            .When()
            .Get($"{_factory.BaseUrl}/api/v1/campaign/{campaignId}")
            .Then()
            .StatusCode(200)
            .Extract().Body("$.status");

        Assert.Equal(donationAmount, raisedAmount);
        Assert.Equal("COMPLETED", campaignStatus);
    }

    [Fact]
    public void Admin_UpdatingCampaignWithStaleRowVersion_ReturnsConflict()
    {
        var token = LoginAsAdmin();
        var categoryId = CreateCategory(token);
        var campaignId = CreateCampaign(token, categoryId);

        var rowVersion = (string)Given()
            .When()
            .Get($"{_factory.BaseUrl}/api/v1/campaign/{campaignId}")
            .Then()
            .StatusCode(200)
            .Extract().Body("$.rowVersion");

        Assert.False(string.IsNullOrEmpty(rowVersion));

        var update = new
        {
            titleAr = "عنوان حملة محدث",
            titleEn = "Updated campaign title",
            descAr = "وصف الحملة بعد التحديث",
            descEn = "Updated campaign description",
            goalAmount = 1000,
            endDate = DateTimeOffset.UtcNow.AddDays(30),
            categoryId,
            rowVersion
        };

        Given()
            .Header("Authorization", $"Bearer {token}")
            .ContentType("application/json")
            .Body(update)
            .When()
            .Put($"{_factory.BaseUrl}/api/v1/campaign/{campaignId}")
            .Then()
            .StatusCode(200);

        Given()
            .Header("Authorization", $"Bearer {token}")
            .ContentType("application/json")
            .Body(update)
            .When()
            .Put($"{_factory.BaseUrl}/api/v1/campaign/{campaignId}")
            .Then()
            .StatusCode(409);
    }

    [Fact]
    public void UnauthorizedUser_CannotCreateCampaign()
    {
        var campaign = new
        {
            titleAr = "حملة غير مصرح بها",
            titleEn = $"Unauthorized campaign {Guid.NewGuid():N}",
            descriptionAr = "وصف الحملة",
            descriptionEn = "Unauthorized campaign description",
            goalCurrency = "USD",
            goalAmount = 1000,
            endDate = DateTimeOffset.UtcNow.AddDays(30),
            categoryId = Guid.NewGuid()
        };

        Given()
            .ContentType("application/json")
            .Body(campaign)
            .When()
            .Post($"{_factory.BaseUrl}/api/v1/campaign")
            .Then()
            .StatusCode(401);
    }

    [Fact]
    public void Admin_CreatesCampaign_ThenDeletesIt()
    {
        var token = LoginAsAdmin();
        var categoryId = CreateCategory(token);
        var campaignId = CreateCampaign(token, categoryId);

        Given()
            .Header("Authorization", $"Bearer {token}")
            .When()
            .Delete($"{_factory.BaseUrl}/api/v1/campaign/{campaignId}")
            .Then()
            .StatusCode(204);

        Given()
            .When()
            .Get($"{_factory.BaseUrl}/api/v1/campaign/{campaignId}")
            .Then()
            .StatusCode(404);
    }

    private string LoginAsAdmin()
    {
        var token = (string)Given()
            .ContentType("application/json")
            .Body(new { email = "admin@test.com", password = "Test@12345" })
            .When()
            .Post($"{_factory.BaseUrl}/api/v1/auth/login")
            .Then()
            .StatusCode(200)
            .Extract().Body("$.token");

        Assert.False(string.IsNullOrEmpty(token));
        return token;
    }

    private Guid CreateCategory(string token)
    {
        var suffix = Guid.NewGuid().ToString("N");
        var categoryId = (string)Given()
            .Header("Authorization", $"Bearer {token}")
            .ContentType("application/json")
            .Body(new
            {
                nameAr = $"فئة {suffix}",
                nameEn = $"Category {suffix}",
                descriptionAr = "وصف فئة الاختبار",
                descriptionEn = "Integration test category"
            })
            .When()
            .Post($"{_factory.BaseUrl}/api/v1/categories")
            .Then()
            .StatusCode(201)
            .Extract().Body("$.id");

        return Guid.Parse(categoryId);
    }

    private Guid CreateCampaign(string token, Guid categoryId, decimal goalAmount = 1000)
    {
        var campaignId = (string)Given()
            .Header("Authorization", $"Bearer {token}")
            .ContentType("application/json")
            .Body(new
            {
                titleAr = "حملة اختبار تكامل",
                titleEn = $"Integration campaign {Guid.NewGuid():N}",
                descriptionAr = "وصف حملة اختبار التكامل",
                descriptionEn = "Integration test campaign description",
                goalCurrency = "USD",
                goalAmount,
                endDate = DateTimeOffset.UtcNow.AddDays(30),
                categoryId
            })
            .When()
            .Post($"{_factory.BaseUrl}/api/v1/campaign")
            .Then()
            .StatusCode(201)
            .Extract().Body("$.id");

        return Guid.Parse(campaignId);
    }
}
