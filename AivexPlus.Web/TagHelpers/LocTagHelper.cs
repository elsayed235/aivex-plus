using AivexPlus.Web.Data;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Razor.TagHelpers;

namespace AivexPlus.Web.TagHelpers;

/// <summary>
/// Writes a text in the page's language and keeps both languages on the element, so the language button can
/// switch without a reload. <c>loc-key</c> also marks it for the dashboard's live preview.
/// </summary>
[HtmlTargetElement(Attributes = "loc")]
[HtmlTargetElement(Attributes = "loc-key")]
public class LocTagHelper : TagHelper
{
    [HtmlAttributeName("loc")] public Loc? Loc { get; set; }
    [HtmlAttributeName("loc-key")] public string? LocKey { get; set; }
    [ViewContext, HtmlAttributeNotBound] public ViewContext View { get; set; } = null!;

    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        var loc = Loc ?? ((Services.SiteContent)View.ViewData["Content"]!).T(LocKey!);
        if (LocKey == "footer.end") loc = new(Year(loc.En), Year(loc.Ar));
        if (LocKey is not null) output.Attributes.SetAttribute("data-k", LocKey);
        output.Attributes.SetAttribute("data-en", loc.For(false));
        output.Attributes.SetAttribute("data-ar", loc.For(true));
        output.TagMode = TagMode.StartTagAndEndTag;
        output.Content.SetContent(loc.For((bool)View.ViewData["Ar"]!));
    }

    static string Year(string s) => s.Replace("{year}", DateTime.UtcNow.Year.ToString());
}
