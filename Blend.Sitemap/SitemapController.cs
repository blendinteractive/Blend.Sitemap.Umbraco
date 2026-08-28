using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Blend.Sitemap
{
    public class SitemapController : Controller
    {
        private readonly ISitemapBuilder _sitemapBuilder;

        public SitemapController(ISitemapBuilder sitemapBuilder)
        {
            _sitemapBuilder = sitemapBuilder;
        }

        [Route("sitemap.xml")]
        public async Task<IActionResult> Sitemap()
        {
            var model = await _sitemapBuilder.GetSitemap();

            return View(model);
        }
    }
}
