using Common.Models;

namespace CarAPI.Services
{
    public interface ISyncService<T> where T:MongoDocument
    {
        HttpResponseMessage Upsert(T record);
        HttpResponseMessage Delete(T record);
    }
}
