using Common.Models;

namespace CarAPI.Repositories
{
    public interface IMongoRepository<T> where T : MongoDocument
    {
        public List<T> GetAllRecords();
        public T InsertRecord(T record);
        T GetRecordById(Guid id);
        void UpsertRecord (T record);
        void DeleteRecord(Guid id);
    }
}
