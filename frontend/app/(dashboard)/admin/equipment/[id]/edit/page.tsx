"use client";

import { useRouter, useParams } from "next/navigation";
import { AdminRoute } from "@/features/auth/components";
import { EquipmentForm } from "@/features/equipment/components";
import { useEquipment } from "@/features/equipment/hooks/use-equipment";
import { useUpdateEquipment } from "@/features/equipment/hooks/use-update-equipment";
import type { EquipmentFormValues } from "@/features/equipment/schemas/equipment-schema";
import { Button } from "@/components/ui/button";
import { Spinner } from "@/components/ui/spinner";

export default function EditEquipmentPage() {
  const router = useRouter();
  const params = useParams();
  const id = parseInt(params.id as string);

  const { equipment, isLoading, error } = useEquipment(id);
  const { update, isLoading: isUpdating } = useUpdateEquipment();

  console.log({ equipment });

  function handleSubmit(values: EquipmentFormValues) {
    update(
      { id, data: values },
      {
        onSuccess: () => {
          router.push("/admin/equipment");
        },
      },
    );
  }

  return (
    <AdminRoute>
      <div className="min-h-screen bg-gray-50">
        <div className="max-w-4xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
          {/* Header */}
          <div className="mb-8 flex items-center justify-between">
            <div>
              <h1 className="text-3xl font-bold text-gray-900">
                Edit Equipment #{id}
              </h1>
              <p className="mt-2 text-gray-600">
                Update equipment specifications
              </p>
            </div>
            <Button
              variant="ghost"
              onClick={() => router.push("/admin/equipment")}
              className="hover:bg-blue-50 hover:text-blue-900 font-semibold transition-colors cursor-pointer"
            >
              ← Back
            </Button>
          </div>

          {/* Content */}
          {isLoading && (
            <div className="flex justify-center items-center py-16">
              <Spinner size="lg" />
            </div>
          )}

          {error && (
            <div className="rounded-md bg-red-50 p-4">
              <p className="text-sm text-red-800">
                Failed to load equipment. Please try again.
              </p>
            </div>
          )}

          {equipment && (
            <EquipmentForm
              defaultValues={{
                ramValue: equipment.ramValue,
                ramUnit: equipment.ramUnit as "GB" | "MB",
                storageValue: equipment.storageValue,
                storageUnit: equipment.storageUnit as "GB" | "TB",
                storageType: equipment.storageType as "SSD" | "HDD" | "SDD",
                usb2Count: equipment.usb2Count,
                usb3Count: equipment.usb3Count,
                usbCCount: equipment.usbCCount,
                weightValue: equipment.weightValue,
                weightUnit: equipment.weightUnit as "Kg" | "Lb",
                psuWatts: equipment.psuWatts,
                processorName: equipment.processorName,
                graphicsCardName: equipment.graphicsCardName,
              }}
              onSubmit={handleSubmit}
              isLoading={isUpdating}
              submitLabel="Update Equipment"
            />
          )}
        </div>
      </div>
    </AdminRoute>
  );
}
