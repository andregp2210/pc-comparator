'use client';

import { useRouter } from 'next/navigation';
import { AdminRoute } from '@/features/auth/components';
import { EquipmentForm } from '@/features/equipment/components';
import { useCreateEquipment } from '@/features/equipment/hooks/use-create-equipment';
import type { EquipmentFormValues } from '@/features/equipment/schemas/equipment-schema';
import { Button } from '@/components/ui/button';

export default function NewEquipmentPage() {
  const router = useRouter();
  const { create, isLoading: isCreating } = useCreateEquipment();

  function handleSubmit(values: EquipmentFormValues) {
    create(values, {
      onSuccess: () => {
        router.push('/admin/equipment');
      },
    });
  }

  return (
    <AdminRoute>
      <div className="min-h-screen bg-gray-50">
        <div className="max-w-4xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
          {/* Header */}
          <div className="mb-8 flex items-center justify-between">
            <div>
              <h1 className="text-3xl font-bold text-gray-900">New Equipment</h1>
              <p className="mt-2 text-gray-600">
                Add a new PC to the equipment catalog
              </p>
            </div>
            <Button
              variant="ghost"
              onClick={() => router.push('/admin/equipment')}
              className="hover:bg-blue-50 hover:text-blue-900 font-semibold transition-colors cursor-pointer"
            >
              ← Back
            </Button>
          </div>

          {/* Form */}
          <EquipmentForm
            onSubmit={handleSubmit}
            isLoading={isCreating}
            submitLabel="Create Equipment"
          />
        </div>
      </div>
    </AdminRoute>
  );
}
