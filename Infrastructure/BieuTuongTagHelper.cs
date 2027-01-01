using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Razor.TagHelpers;

namespace SuDia.Web.Infrastructure;

/// <summary>Thêm ?v=mã-file vào &lt;use href="/images/bieu-tuong.svg#ten"&gt; để trình duyệt không dùng bộ icon cũ (asp-append-version không hỗ trợ thẻ use).</summary>
[HtmlTargetElement("use", Attributes = "href")]
public class BieuTuongTagHelper(IFileVersionProvider phienBan) : TagHelper
{
    public string Href { get; set; } = "";

    [ViewContext, HtmlAttributeNotBound]
    public ViewContext ViewContext { get; set; } = null!;

    public override void Process(TagHelperContext context, TagHelperOutput output) =>
        output.Attributes.SetAttribute("href", phienBan.AddFileVersionToPath(ViewContext.HttpContext.Request.PathBase, Href));
}
