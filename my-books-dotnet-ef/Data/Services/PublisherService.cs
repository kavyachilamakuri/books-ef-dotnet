using my_books_dotnet_ef.Data.Models;

namespace my_books_dotnet_ef.Data.Services
{
    public class PublisherService
    {
        private readonly AppDbContext _appDbContext;

        public PublisherService(AppDbContext appDbContext)
        {
            this._appDbContext = appDbContext;
        }
        public Publisher AddPublisher(PublisherVM pub)
        {
            var _pub = new Publisher()
            {

                Publishername = pub.Publishername

            };
            _appDbContext.Publishers.Add(_pub);
            _appDbContext.SaveChanges();
            return _pub;

        }
        public List<Publisher> GetPublishers()
        {
            var list = _appDbContext.Publishers.ToList();
            return list;
        }
        public Publisher GetPublisherById(int id)
        {
            //var auth=_appDbContext.Authors.Find((a)=>a.Id == id).Firs;
            var pub = _appDbContext.Publishers.FirstOrDefault(b => b.Id == id);
            return pub;
        }
        public PublisherWithBooksAndAuthorsVM GetPublisherWithBooksAndAuthorsVM(int id)
        {
            var pub=_appDbContext.Publishers.Where(p=>p.Id == id).Select(a=>new PublisherWithBooksAndAuthorsVM()
            {
                Publishername = a.Publishername,
                BookAuthors=a.Books.Select(z=>new BookAuthorsVm()
                {
                    BookName=z.Name,
                    AuthorNames=z.Book_Authors.Select(z=>z.Author.FullName).ToList(),
                }).ToList(),

            }).FirstOrDefault();
            return pub;
        }

        public void DeletePublisherById(int id)
        {
            var pub=_appDbContext.Publishers.FirstOrDefault(p=>p.Id == id);
            if (pub != null) {

                _appDbContext.Publishers.Remove(pub);
                _appDbContext.SaveChanges();
            }
            //throw new NotImplementedException();
        }
    }
}
