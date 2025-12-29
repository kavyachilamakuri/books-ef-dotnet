using my_books_dotnet_ef.Data.Models;

namespace my_books_dotnet_ef.Data.Services
{
    public class AuthorsService
    {
        private AppDbContext _appDbContext;
        public AuthorsService(AppDbContext appDbContext)
        {
            this._appDbContext = appDbContext;
        }
        public void AddAuthor(AuthorVM author)
        {
            var _author = new Author()
            {

             FullName=author.FullName

            };
            _appDbContext.Authors.Add(_author);
            _appDbContext.SaveChanges();

        }
        public List<Author> GetAuthors()
        {
            var list = _appDbContext.Authors.ToList();
            return list;
        }
        public Author GetAuthorById(int id)
        {
            //var auth=_appDbContext.Authors.Find((a)=>a.Id == id).Firs;
            var author = _appDbContext.Authors.FirstOrDefault(b => b.Id == id);
            return author;
        }
        public AuthorWithBooksVM GetAuthorWithBooks(int id)
        {
            var _auth = _appDbContext.Authors.Where(x => x.Id == id).Select(b => new AuthorWithBooksVM()
            {
                FullName = b.FullName,
                Books = b.Book_Authors.Select(x => x.Book.Name).ToList(),
            }).FirstOrDefault();
            return _auth;
        }
    }
}
