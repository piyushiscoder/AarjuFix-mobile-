namespace AarjuFix.Mobile.Models;

// These classes mirror the JSON returned by the website's /api endpoints
// (AARJU/Controllers/MobileApiController.cs).

public class SiteSettings
{
    public string BrandName { get; set; } = "AarjuFix";
    public string? Tagline { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public List<string> PromiseList { get; set; } = new();
}

public class City
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Slug { get; set; } = "";

    public override string ToString() => Name;
}

public class ServiceSummary
{
    public int Id { get; set; }
    public string Slug { get; set; } = "";
    public string Name { get; set; } = "";
    public string? Icon { get; set; }
    public string Title { get; set; } = "";
    public decimal Rating { get; set; }
    public string RatingCount { get; set; } = "";

    public string RatingText => $"★ {Rating:0.00}";
}

public class ServicePageInfo : ServiceSummary
{
    public List<string> TrustBadgeList { get; set; } = new();
    public string? BannerSubtitle { get; set; }
    public string? BannerTitle { get; set; }
    public string? BannerCode { get; set; }
}

public class ServiceItem
{
    public int Id { get; set; }
    public int CategoryId { get; set; }
    public string Name { get; set; } = "";
    public decimal Rating { get; set; }
    public string? ReviewCount { get; set; }
    public int Price { get; set; }
    public int? Mrp { get; set; }
    public int? MemberPrice { get; set; }
    public string? Tag { get; set; }
    public string? Icon { get; set; }
    public int? OptionsCount { get; set; }
    public List<string> DescriptionList { get; set; } = new();
    public int DiscountPercent { get; set; }
}

public class ServiceCategory
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string? Icon { get; set; }
    public List<ServiceItem> Items { get; set; } = new();
}

public class Faq
{
    public string Question { get; set; } = "";
    public string Answer { get; set; } = "";
}

public class ServiceArea
{
    public string Name { get; set; } = "";
}

public class HomeResponse
{
    public SiteSettings Settings { get; set; } = new();
    public List<City> Cities { get; set; } = new();
    public City? SelectedCity { get; set; }
    public List<ServiceSummary> Services { get; set; } = new();
}

public class ServiceDetailResponse
{
    public ServicePageInfo Page { get; set; } = new();
    public City City { get; set; } = new();
    public List<ServiceCategory> Categories { get; set; } = new();
    public List<Faq> Faqs { get; set; } = new();
    public List<ServiceArea> Areas { get; set; } = new();
    public List<string> Promise { get; set; } = new();
}

public class SearchItemResult
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public int Price { get; set; }
    public decimal Rating { get; set; }
    public string CategoryName { get; set; } = "";
    public string PageSlug { get; set; } = "";
    public string PageName { get; set; } = "";
}

public class SearchResponse
{
    public string Query { get; set; } = "";
    public List<ServiceSummary> Services { get; set; } = new();
    public List<SearchItemResult> Items { get; set; } = new();
}

public class BookingLine
{
    public int ItemId { get; set; }
    public int Qty { get; set; }
}

public class BookingRequest
{
    public string Name { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Email { get; set; } = "";
    public string CitySlug { get; set; } = "";
    public string? Address { get; set; }
    public string? Note { get; set; }
    public List<BookingLine> Items { get; set; } = new();
}

public class BookingResponse
{
    public int BookingId { get; set; }
    public int Total { get; set; }
    public string Message { get; set; } = "";
}

public class FeedbackRequest
{
    public string Name { get; set; } = "";
    public string? Email { get; set; }
    public int Rating { get; set; }
    public string Message { get; set; } = "";
}

public class MessageResponse
{
    public string Message { get; set; } = "";
}
