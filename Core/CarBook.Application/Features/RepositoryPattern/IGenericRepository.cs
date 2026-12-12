using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarBook.Application.Features.RepositoryPattern
{
    // İkinci desen: klasik, senkron Repository.
    // Adı 'Generic' ama GetCommentsByBlogId gibi yoruma özel metotlar içeriyor; pratikte sadece
    // Comment için kullanılabiliyor. Bu metotlar ayrı bir ICommentRepository'de olmalıydı.
    public interface IGenericRepository<T> where T : class
    {
        List<T> GetAll();
        void Create(T entity);
        void Update(T entity);
        void Remove(T entity);
        T GetById(int id);
        List<T> GetCommentsByBlogId(int id);
        public int GetCountCommentByBlog(int id);
    }
}
