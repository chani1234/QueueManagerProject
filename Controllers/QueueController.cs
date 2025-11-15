using Microsoft.AspNetCore.Mvc;
using MediatR;
using System.Threading.Tasks;
using System;
using QueueManager.Application.Commands;
using QueueManager.Application.Queries;
using QueueManager.Application.DTOs;
using System.Collections;
using AutoMapper;

namespace QueueManager.Api.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class QueueController(IMediator mediator, IMapper mapper) : ControllerBase
    {
        private readonly IMediator _mediator = mediator;
        private readonly IMapper _mapper = mapper;

        /// <summary>
        /// מחזיר את כל התורים הקיימים במערכת.
        /// </summary>
        /// <remarks>
        /// דוגמה:
        ///     GET /api/queues 
        /// </remarks>
        /// <returns>רשימת כל התורים הקיימים.</returns>
        /// <response code="200">רשימת התורים הוחזרה בהצלחה</response>
        [HttpGet]
        public async Task<IActionResult> GetAllQueue()
        {
            var result = await _mediator.Send(new GetQueuesQuery());
            return Ok(result);
        }
        /// <summary>
        /// מחזיר תור לפי מזהה.
        /// </summary>
        /// <param name="id">המזהה של התור שברצונך לשלוף.</param>
        /// <returns>מחזיר את התור במידה והוא קיים, אחרת 404 Not Found.</returns>
        /// <response code="200">נמצא והוחזר בהצלחה התור.</response>
        /// <response code="404">לא נמצא תור עם המזהה שסופק.</response>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetQueueById(Guid id)
        {
            var result = await _mediator.Send(new GetQueueByIdQuery(id));
            if (result == null) return NotFound();
            return Ok(result);
        }
        /// <summary>
        /// יוצר תור חדש במערכת.
        /// </summary>
        /// <param name="command">האובייקט שמכיל את פרטי התור ליצירה.</param>
        /// <returns>מחזיר את התור החדש שנוצר.</returns>
        /// <response code="201">התור נוצר בהצלחה. מחזיר את התור שנוצר.</response>
        /// <response code="400">בקשה שגויה – פרמטרים לא תקינים או חסרים.</response>
        [HttpPost]
        public async Task<IActionResult> CreateQueue([FromBody] CreateQueueDto create)
        {
            CreateQueueCommand command = _mapper.Map<CreateQueueCommand>(create);
            var created = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetQueueById), new { id = created.Id }, created);
        }
        /// <summary>
        /// מעדכן תור קיים לפי המזהה שסופק.
        /// </summary>
        /// <param name="id">המזהה של התור שברצונך לעדכן.</param>
        /// <param name="command">האובייקט שמכיל את הפרטים המעודכנים של התור.</param>
        /// <returns>מחזיר את התור המעודכן במידה והעדכון הצליח.</returns>
        /// <response code="200">התור עודכן בהצלחה ומוחזר בהצלחה.</response>
        /// <response code="400">הבקשה שגויה – המזהה ב־URL לא תואם למזהה בגוף הבקשה.</response>
        /// <response code="404">לא נמצא תור עם המזהה שסופק.</response>
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateQueue(Guid id, [FromBody] UpdateQueueDto update)
        {
            var command = _mapper.Map<UpdateQueueCommand>(update, opts => opts.Items["Id"] = id);
            var updated = await _mediator.Send(command);
            if (updated == null) return NotFound();
            return Ok(updated);
        }
        /// <summary>
        /// מוחק תור קיים לפי המזהה שסופק.
        /// </summary>
        /// <param name="id">המזהה של התור שברצונך למחוק.</param>
        /// <returns>קוד HTTP מתאים בהתאם לתוצאה.</returns>
        /// <response code="204">התור נמחק בהצלחה. אין תוכן מוחזר.</response>
        /// <response code="404">לא נמצא תור עם המזהה שסופק.</response>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteQueue(Guid id)
        {
            var success = await _mediator.Send(new DeleteQueueCommand(id));
            if (!success) return NotFound();
            return NoContent();
        }
    }
}
