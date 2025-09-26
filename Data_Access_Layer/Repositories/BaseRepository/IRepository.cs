namespace Data_Access_Layer.Repositories.BaseRepository;

public interface IRepository<TEntity> 
    where TEntity : BaseEntity
{
    TEntity? GetById(int id);
    IEnumerable<TEntity> GetAll(bool TrackChanges = false);
    IQueryable<TEntity> GetAllAsQueryable();
    int Add(TEntity item);
    int Update(TEntity item);
    int  Delete(TEntity item);
}
