using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SignalR.BusinessLayer.Abstract;
using SignalR.DtoLayer.SocialMediaDto;
using SignalR.EntityLayer.Entities;

namespace SignalRApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SocialMediaController : ControllerBase
    {
        private readonly ISocialMediaService _socialMediaService;

        public SocialMediaController(ISocialMediaService socialMediaService)
        {
            _socialMediaService = socialMediaService;
        }

        [HttpGet]

        public IActionResult SocialMediaList()
        {
            var value = _socialMediaService.TGetListAll().Select(item => new ResultSocialMediaDto
            {
                SocialMediaID = item.SocialMediaID,
                Name = item.Name,
                URL = item.URL,
                Icon = item.Icon
            }).ToList();
            return Ok(value);
        }

        [HttpPost]

        public IActionResult CreateSocialMedia(CreateSocialMediaDto createSocialMediaDto)
        {
            _socialMediaService.TAdd(new SocialMedia()
            {
                Name = createSocialMediaDto.Name,
                URL = createSocialMediaDto.URL,
                Icon = createSocialMediaDto.Icon
            });
            
            return Ok("Sosyal Medya Bilgisi Eklendi");
        }


        [HttpDelete("{id}")]

        public IActionResult DeleteSocialMedia(int id)
        {
            var value = _socialMediaService.TGetById(id);
            _socialMediaService.TDelete(value);
            return Ok("Sosyal Medya Bilgisi Silindi");
        }

        [HttpPut]

        public IActionResult UpdateSocialMedia(UpdateSocialMediaDto updateSocialMediaDto)
        {
            _socialMediaService.TUpdate(new SocialMedia()
            {
                SocialMediaID = updateSocialMediaDto.SocialMediaID,
                Name = updateSocialMediaDto.Name,
                URL = updateSocialMediaDto.URL,
                Icon = updateSocialMediaDto.Icon
            });
           
            return Ok("Sosyal Medya Bilgisi Güncellendi");
        }

        [HttpGet("{id}")]

        public IActionResult GetSocialMedia(int id)
        {
            var value = _socialMediaService.TGetById(id);
            return Ok(value);
        }
    }
}
