using Microsoft.AspNetCore.Mvc;
using BooksAndAuthors.Database;

namespace BooksAndAuthors.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
    private readonly DatabaseContext databaseContext;

    public BooksController(DatabaseContext databaseContext)
    {
        this.databaseContext = databaseContext;

        if(!databaseContext.Books.Any())
        {
            var initialListOfBooks = new List<Book>
            {
                new Book
                {
                    Id = 1,
                    Title = "Title 1",
                    NumberOfPages = 100
                },
                new Book
                {
                    Id = 2,
                    Title = "Title 2",
                    NumberOfPages = 200
                },
                new Book
                {
                    Id = 3,
                    Title = "Title 3",
                    NumberOfPages = 300
                }
            };

            databaseContext.Books.AddRange(initialListOfBooks);
            databaseContext.SaveChanges();
        }
    }

    //public class Book
    //{
    //    public int Id { get; set; }
    //    public string Title { get; set; }
    //}

    //static public List<Book> Books = new List<Book>()
    //{
    //    new Book
    //    {
    //        Id = 1,
    //        Title = "Title 1"
    //    },
    //    new Book
    //    {
    //        Id = 2,
    //        Title = "Title 2"
    //    },
    //    new Book
    //    {
    //        Id = 3,
    //        Title = "Title 3"
    //    }
    //};

    //[HttpGet]
    //public List<Book> GetAll()
    //{
    //    return Books;
    //}

    [HttpGet("GetAll")]
    public ActionResult Get()
    {
        var books = databaseContext.Books.ToList();

        return Ok(books);
    }

    //[HttpDelete]
    //public ActionResult RemoveItem([FromQuery] int id)
    //{
    //    var item = Books.FirstOrDefault(x => x.Id == id);

    //    if (item == null)
    //    {
    //        return NotFound();
    //    }

    //    Books.Remove(item);
    //    return Ok();
    //}

    //[HttpPost]
    //public ActionResult AddItem([FromBody]Book newBook)
    //{
    //    Books.Add(newBook);

    //    return Created($"/api/books/{newBook.Id}", newBook);
    //}

    //[HttpPut]
    //public ActionResult UpdatedItem([FromQuery] int id, [FromBody]Book updatedItem)
    //{
    //    var index = Books.FindIndex(x => x.Id == id);

    //    if (index == -1)
    //    {
    //        return NotFound();
    //    }

    //    Books[index] = updatedItem;
    //    return Ok();
    //}

    //#region (Taking Parameter from Route)

    [HttpGet("GetItem/{id}")]
    public ActionResult GetItem([FromRoute] int id)
    {
        var entry = databaseContext.Books.FirstOrDefault(b => b.Id == id);

        if(entry == null)
        {
            return NotFound();
        }

        return Ok(entry); 
    }

    //[HttpDelete("DeleteItem/{id}")]
    //public ActionResult DeleteItem([FromRoute] int id)
    //{
    //    return Ok();
    //}

    //[HttpPost("AddItem")]
    //public ActionResult AddNewItem([FromBody] Book newBook)
    //{
    //    Books.Add(newBook);

    //    return Created($"/api/books/{newBook.Id}", newBook);
    //}

    //[HttpPut("UpdatedItem/{id}")]
    //public ActionResult UpdateItem([FromRoute] int id, [FromBody] Book updatedItem)
    //{
    //    var index = Books.FindIndex(x => x.Id == id);

    //    if (index == -1)
    //    {
    //        return NotFound();
    //    }

    //    Books[index] = updatedItem;
    //    return Ok();
    //}

    //#endregion

    //#region(Taking Parameter from Query)

    //[HttpGet("GetItemByTitle")]
    //public Book GetItemByTitle([FromQuery]string title)
    //{
    //    return Books.FirstOrDefault(t => t.Title == title);
    //}

    //#endregion
}
