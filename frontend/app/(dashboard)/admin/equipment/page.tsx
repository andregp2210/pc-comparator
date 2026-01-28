"use client";

import { useState } from "react";
import { useRouter } from "next/navigation";
import { Pencil, Trash2 } from "lucide-react";
import { AdminRoute } from "@/features/auth/components";
import { useEquipmentList } from "@/features/equipment/hooks/use-equipment-list";
import { useDeleteEquipment } from "@/features/equipment/hooks/use-delete-equipment";
import { DeleteEquipmentDialog } from "@/features/equipment/components";
import { Button } from "@/components/ui/button";
import { Spinner } from "@/components/ui/spinner";
import { Badge } from "@/components/ui/badge";
import { Pagination } from "@/components/ui/pagination";

export default function AdminEquipmentPage() {
  const router = useRouter();
  const [deleteId, setDeleteId] = useState<number | null>(null);

  const [currentPage, setCurrentPage] = useState(1);

  const { equipment, isLoading, error, refetch, pagination } = useEquipmentList({
    page: currentPage,
    pageSize: 5,
    sortBy: "createdAt",
    sortOrder: "desc",
  });

  function handlePageChange(page: number) {
    setCurrentPage(page);
    window.scrollTo({ top: 0, behavior: 'smooth' });
  }

  const { deleteEquipment, isLoading: isDeleting } = useDeleteEquipment();

  function handleDelete() {
    if (deleteId === null) return;

    deleteEquipment(deleteId, {
      onSuccess: () => {
        setDeleteId(null);
        refetch();
      },
    });
  }

  return (
    <AdminRoute>
      <div className="min-h-screen bg-gray-50">
        <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
          {/* Header */}
          <div className="mb-8">
            <h1 className="text-3xl font-bold text-gray-900">
              Equipment Management
            </h1>
            <p className="mt-2 text-gray-600">
              Manage equipment catalog - Create, update, and delete items
            </p>
          </div>

          {/* Add Equipment Button */}
          <div className="mb-4 flex justify-end">
            <Button
              onClick={() => router.push("/admin/equipment/new")}
              className="bg-gradient-to-r from-blue-600 to-indigo-600 hover:from-blue-700 hover:to-indigo-700 text-white font-semibold shadow-lg hover:scale-[1.02] hover:shadow-xl transition-all cursor-pointer"
            >
              + New Equipment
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

          {!isLoading && !error && (
            <>
              <div className="mb-4 flex items-center justify-between">
                <p className="text-sm text-gray-600 font-medium">
                  Showing {equipment.length} of {pagination?.totalItems ?? 0} items
                </p>
              </div>
              <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
              {equipment.length === 0 ? (
                <div className="col-span-full bg-white rounded-lg border-2 border-gray-200 p-8 text-center">
                  <p className="text-gray-500 font-medium">No equipment found. Create your first one!</p>
                </div>
              ) : (
                equipment.map((item) => (
                  <div
                    key={item.id}
                    className="bg-white rounded-lg border-2 border-blue-200 shadow-lg overflow-hidden cursor-pointer hover:shadow-xl hover:-translate-y-1 transition-all"
                    onClick={() => router.push(`/admin/equipment/${item.id}/edit`)}
                  >
                    <div className="bg-gradient-to-r from-blue-50 to-indigo-50 px-4 py-3 border-b-2 border-blue-100 flex items-center justify-between">
                      <div className="flex items-center gap-3">
                        <span className="text-sm font-bold text-blue-900">#{item.id}</span>
                        {item.performanceScore && (
                          <Badge className="bg-gradient-to-r from-blue-600 to-indigo-600 text-white font-bold">
                            {item.performanceScore.toFixed(1)}
                          </Badge>
                        )}
                      </div>
                      <div className="flex gap-1">
                        <Button
                          variant="ghost"
                          size="sm"
                          onClick={(e) => {
                            e.stopPropagation();
                            router.push(`/admin/equipment/${item.id}/edit`);
                          }}
                          className="h-8 w-8 p-0 hover:bg-blue-100 group"
                          title="Edit"
                        >
                          <Pencil className="h-4 w-4 text-blue-600 group-hover:scale-110 transition-transform" />
                        </Button>
                        <Button
                          variant="ghost"
                          size="sm"
                          onClick={(e) => {
                            e.stopPropagation();
                            setDeleteId(item.id);
                          }}
                          className="h-8 w-8 p-0 hover:bg-red-50 group"
                          title="Delete"
                        >
                          <Trash2 className="h-4 w-4 text-red-600 group-hover:scale-110 transition-transform" />
                        </Button>
                      </div>
                    </div>

                    <div className="p-4 space-y-3">
                      <div className="grid grid-cols-2 gap-3 text-sm">
                        <div>
                          <span className="text-xs text-gray-600 font-medium">RAM</span>
                          <p className="font-semibold text-gray-900">{item.ramValue} {item.ramUnit}</p>
                        </div>
                        <div>
                          <span className="text-xs text-gray-600 font-medium">Storage</span>
                          <p className="font-semibold text-gray-900 flex items-center gap-1 flex-wrap">
                            {item.storageValue} {item.storageUnit}
                            <Badge variant="secondary" className="text-xs">{item.storageType}</Badge>
                          </p>
                        </div>
                        <div>
                          <span className="text-xs text-gray-600 font-medium">Weight</span>
                          <p className="font-semibold text-gray-900">{item.weightDisplay}</p>
                        </div>
                        <div>
                          <span className="text-xs text-gray-600 font-medium">PSU</span>
                          <p className="font-semibold text-gray-900">{item.psuWatts}W</p>
                        </div>
                      </div>

                      <div className="pt-2 border-t border-gray-100 space-y-2">
                        <div>
                          <span className="text-xs text-gray-600 font-medium">Processor</span>
                          <p className="text-xs font-medium text-gray-900 truncate" title={item.processorName}>
                            {item.processorName}
                          </p>
                        </div>
                        <div>
                          <span className="text-xs text-gray-600 font-medium">Graphics</span>
                          <p className="text-xs font-medium text-gray-900 truncate" title={item.graphicsCardName}>
                            {item.graphicsCardName}
                          </p>
                        </div>
                      </div>
                    </div>
                  </div>
                ))
              )}
              </div>
              <Pagination
                currentPage={currentPage}
                totalPages={Math.ceil((pagination?.totalItems ?? 0) / (pagination?.pageSize ?? 5))}
                onPageChange={handlePageChange}
              />
            </>
          )}
        </div>
      </div>

      {/* Delete Confirmation Dialog */}
      <DeleteEquipmentDialog
        open={deleteId !== null}
        onOpenChange={(open) => !open && setDeleteId(null)}
        onConfirm={handleDelete}
        equipmentId={deleteId ?? 0}
        isLoading={isDeleting}
      />
    </AdminRoute>
  );
}
