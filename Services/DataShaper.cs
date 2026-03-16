using Services.Contracts;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    //DataShaper, gelen nesneleri(Entity) çalışma zamanında istenilen alanlara göre şekillendirir.
    public class DataShaper<T> : IDataShaper<T> where T : class
    {
        public PropertyInfo[] Properties { get; set; } // Çalışma zamanında T tipindeki nesnenin tüm Property (özellik) bilgilerini tutar.

        public DataShaper()
        {
            // Reflection kullanarak T tipindeki sınıfın tüm halka açık (Public) ve nesneye ait (Instance) özelliklerini (id, title, price vb.) bir kez alıyoruz.
            Properties = typeof(T)
               .GetProperties(BindingFlags.Public | BindingFlags.Instance);
        }



        public IEnumerable<ExpandoObject> ShapeData(IEnumerable<T> entities, string fieldsString)
        {
            var requiredFields = GetRequiredProperties(fieldsString);
            return FetchData(entities, requiredFields);
        }

        public ExpandoObject ShapeData(T entity, string fieldsString)
        {
            var requiredProperties = GetRequiredProperties(fieldsString);
            return FetchDataForEntity(entity, requiredProperties);
        }


        private IEnumerable<PropertyInfo> GetRequiredProperties(string fieldsString)
        {
            var requiredFields = new List<PropertyInfo>();

            if (!string.IsNullOrWhiteSpace(fieldsString))
            {
                var fields = fieldsString.Split(',', StringSplitOptions.RemoveEmptyEntries); //Bu işlemden bir array gelecek.

                foreach (var field in fields)
                {
                    var property = Properties
                        .FirstOrDefault(pi => pi.Name.Equals(field.Trim(),
                        StringComparison.InvariantCultureIgnoreCase));

                    if (property is null)
                        continue;

                    requiredFields.Add(property);
                }
            }
            else
            {
                requiredFields = Properties.ToList();
            }

            return requiredFields;
        }


        //ExpandoObject --> Runtime da dönen veriye göre türü belli olur. Var anahtar kelimesi gibidir. Hangi veritipi geleceği belli olmaz.
        private ExpandoObject FetchDataForEntity(T entity, IEnumerable<PropertyInfo> requiredProperties) // requiredProperties -> Kullanıcının istediği alanların (Price, Title vb.) listesi.
        {
            var shapedObject = new ExpandoObject(); //Expando = genişletici - Runtime da türünün belli olmasını istediğimiz bir nesne tanımlıyoruz.

            foreach (var property in requiredProperties)
            {
                var objectPropertyValue = property.GetValue(entity);
                shapedObject.TryAdd(property.Name, objectPropertyValue);
            }
            return shapedObject;
        }

        private IEnumerable<ExpandoObject> FetchData(IEnumerable<T> entities, IEnumerable<PropertyInfo> requiredProperties)
        {
            var shapedData = new List<ExpandoObject>();

            foreach (var entity in entities)
            {
                var shapedObject = FetchDataForEntity(entity, requiredProperties);
                shapedData.Add(shapedObject);
            }
            return shapedData;
        }

    }
}
