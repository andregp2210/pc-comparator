using System.Linq.Expressions;
using PCComparator.Domain.Enums;
using EquipmentEntity = PCComparator.Domain.Entities.Equipment;

namespace PCComparator.Application.Features.Equipment.Queries.GetEquipments;
public static class EquipmentExpressions
{
    public static Expression<Func<EquipmentEntity, decimal>> RAMInGB()
    {

        return equipment => equipment.RAMUnit == RAMUnit.GB ? equipment.RAMValue : equipment.RAMUnit == RAMUnit.MB ? equipment.RAMValue / 1024m : equipment.RAMValue * 1024m;
    }

    public static Expression<Func<EquipmentEntity, decimal>> StorageInGB()
    {
        return equipment => equipment.StorageUnit == StorageUnit.GB ? equipment.StorageValue : equipment.StorageValue * 1024m;
        ;
    }

    public static Expression<Func<EquipmentEntity, decimal>> WeightInKg()
    {
        return equipment => equipment.WeightUnit == WeightUnit.Kg ? equipment.WeightValue : equipment.WeightValue * 2.20462m;
        ;
    }
}
