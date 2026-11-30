using System.Data;

namespace MeatDeliveryWebService
{
    public interface IModelCreator<T>
    {
        T CreateModel(IDataReader dataReader);
    }
}
