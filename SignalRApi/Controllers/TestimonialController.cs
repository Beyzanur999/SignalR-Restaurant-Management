using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SignalR.BusinessLayer.Abstract;
using SignalR.DtoLayer.TestimonialDto;
using SignalR.EntityLayer.Entities;

namespace SignalRApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestimonialController : ControllerBase
    {
        private readonly ITestimonialService _testimonialService;

        public TestimonialController(ITestimonialService testimonialService)
        {
            _testimonialService = testimonialService;
        }

        [HttpGet]

        public IActionResult TestimonialList()
        {
            var value = _testimonialService.TGetListAll().Select(item => new ResultTestimonialDto
            {
                TestimonialID = item.TestimonialID,
                Name = item.Name,
                Title = item.Title,
                Comment = item.Comment,
                ImageURL = item.ImageURL,
                Status = item.Status
            }).ToList();
            return Ok(value);
        }

        [HttpPost]

        public IActionResult CreateTestimonial(CreateTestimonialDto createTestimonialDto)
        {
            _testimonialService.TAdd(new Testimonial()
            {
                Name = createTestimonialDto.Name,
                Title = createTestimonialDto.Title,
                Comment = createTestimonialDto.Comment,
                ImageURL = createTestimonialDto.ImageURL,
                Status = createTestimonialDto.Status
            });

           
            return Ok("Müşteri yorum bilgisi eklendi");
        }

        [HttpDelete("{id}")]

        public IActionResult DeleteTestimonial(int id)
        {
            var testimonial = _testimonialService.TGetById(id);
            _testimonialService.TDelete(testimonial);
            return Ok("Müşteri yorum bilgisi silindi");
        }

        [HttpPut]

        public IActionResult UpdateTestimonial(UpdateTestimonialDto updateTestimonialDto)
        {
            _testimonialService.TUpdate(new Testimonial()
            {
                TestimonialID = updateTestimonialDto.TestimonialID,
                Name = updateTestimonialDto.Name,
                Title = updateTestimonialDto.Title,
                Comment = updateTestimonialDto.Comment,
                ImageURL = updateTestimonialDto.ImageURL,
                Status = updateTestimonialDto.Status
            });

           
            return Ok("Müşteri yorum bilgisi güncellendi");
        }

        [HttpGet("{id}")]

        public IActionResult GetTestimonialById(int id)
        {
            var value = _testimonialService.TGetById(id);
            return Ok(value);
        }
    }
}
