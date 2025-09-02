
using CognitiveLoadMeasurer.Domain.Models.Interfaces;

namespace CognitiveLoadMeasurer.Domain.Models
{
    public class BaseEntity: IBaseEntity
    {
       // [Key]
        // Dit is nodig zodat we in de generics UpdateAsync code kunnen opzoeken wat het type is van de primary key.
        // Mogelijk erven niet alle klassen van BaseEntity en is ergens MyClassId als primary key gedefinieerd.
        // In de UpdateAsync methode wordt die key gebruikt om te controleren of EF het object heeft gemarkeerd als "Added" of "Modified" .
        // UpdateAsync werkt alleen als er met Guid wordt gewerkt in toekomstige klassen.
        // Een alternatief was om in UpdateAsync de waarde van een property "Id" op te zoeken. Echter, dan moet je weer de garantie hebben dat alle db klassen een primary key genaamd Id hebben. Bijvoorbeeld deze code (waar niet is voor gekozen);
        //                  var entityType = entity.GetType();
       //                   var entityIdProperty = entityType.GetProperty("Id");
       //                   var entityIdValue = entityIdProperty?.GetValue(entity);
        public Guid Id { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdateAt { get; set; }
    }
}

