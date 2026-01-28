'use client';

import { useState, useEffect } from 'react';
import { ProtectedRoute } from '@/features/auth/components';
import { EquipmentGrid, EquipmentFilters, FilterValues } from '@/features/equipment/components';
import { useEquipmentList } from '@/features/equipment/hooks/use-equipment-list';
import { useComparisonStore } from '@/features/comparison/store/comparison-store';
import { Spinner } from '@/components/ui/spinner';
import { Pagination } from '@/components/ui/pagination';
import { Button } from '@/components/ui/button';
import { Filter } from 'lucide-react';
import { Sheet, SheetContent, SheetHeader, SheetTitle, SheetTrigger } from '@/components/ui/sheet';
import { Equipment } from '@/shared/types/api.types';
import { useDebounce } from '@/shared/hooks/use-debounce';

export default function EquipmentPage() {
  const [filters, setFilters] = useState<FilterValues>({
    sortBy: 'performanceScore',
    sortOrder: 'desc',
  });
  const [mobileFiltersOpen, setMobileFiltersOpen] = useState(false);

  const { addToSlot, slot1, slot2 } = useComparisonStore();

  const [currentPage, setCurrentPage] = useState(1);

  // Debounce filter values to avoid excessive API calls
  const debouncedMinRAM = useDebounce(filters.minRAM, 500);
  const debouncedMaxRAM = useDebounce(filters.maxRAM, 500);
  const debouncedMinWeight = useDebounce(filters.minWeight, 500);
  const debouncedMaxWeight = useDebounce(filters.maxWeight, 500);

  // Map frontend sort values to backend expected values
  const mapSortByToBackend = (sortBy?: string) => {
    const mapping: Record<string, string> = {
      'ramInGB': 'ramvalue',
      'storageInGB': 'storagevalue',
      'weightInKg': 'weightvalue',
      'performanceScore': 'performancescore',
      'createdAt': 'createdat',
    };
    return sortBy ? mapping[sortBy] || sortBy : undefined;
  };

  const queryParams = {
    page: currentPage,
    pageSize: 5,
    ...(debouncedMinRAM && { minRAM: parseInt(debouncedMinRAM) }),
    ...(debouncedMaxRAM && { maxRAM: parseInt(debouncedMaxRAM) }),
    ...(filters.storageType && { storageType: filters.storageType }),
    ...(debouncedMinWeight && { minWeight: parseFloat(debouncedMinWeight) }),
    ...(debouncedMaxWeight && { maxWeight: parseFloat(debouncedMaxWeight) }),
    ...(filters.sortBy && { sortBy: mapSortByToBackend(filters.sortBy) }),
    ...(filters.sortOrder && { sortOrder: filters.sortOrder }),
  };

  const { equipment, pagination, isLoading, error } = useEquipmentList(queryParams);

  // Reset to page 1 when debounced filters change
  useEffect(() => {
    setCurrentPage(1);
  }, [debouncedMinRAM, debouncedMaxRAM, debouncedMinWeight, debouncedMaxWeight, filters.storageType]);

  function handleFilterChange(newFilters: FilterValues) {
    setFilters(newFilters);
  }

  function handleFilterReset() {
    setFilters({
      sortBy: 'performanceScore',
      sortOrder: 'desc',
    });
    setCurrentPage(1);
  }

  function handlePageChange(page: number) {
    setCurrentPage(page);
    window.scrollTo({ top: 0, behavior: 'smooth' });
  }

  function handleAddToComparison(equipment: Equipment) {
    addToSlot(equipment);
  }

  const comparisonIds = [slot1?.id, slot2?.id].filter(
    (id): id is number => id !== undefined
  );

  return (
    <ProtectedRoute>
      <div className="min-h-screen bg-gray-50">
        <div className="max-w-[1600px] mx-auto px-6 sm:px-8 lg:px-12 py-8">
          {/* Header */}
          <div className="mb-8">
            <h1 className="text-3xl font-bold text-gray-900">Equipment Catalog</h1>
            <p className="mt-2 text-gray-600">
              Browse and compare computer equipment specifications
            </p>
          </div>

          <div className="grid grid-cols-1 lg:grid-cols-5 gap-8">
            {/* Filters Sidebar - Desktop */}
            <aside className="hidden lg:block lg:col-span-1">
              <div className="sticky top-6">
                <EquipmentFilters
                  values={filters}
                  onChange={handleFilterChange}
                  onReset={handleFilterReset}
                />
              </div>
            </aside>

            {/* Equipment Grid */}
            <main className="lg:col-span-4">
              {/* Mobile Filters Button */}
              <div className="lg:hidden mb-4">
                <Sheet open={mobileFiltersOpen} onOpenChange={setMobileFiltersOpen}>
                  <SheetTrigger asChild>
                    <Button
                      variant="outline"
                      className="w-full border-2 border-blue-200 font-semibold hover:bg-blue-50 hover:text-blue-900 gap-2"
                    >
                      <Filter className="h-4 w-4" />
                      Filters & Sorting
                    </Button>
                  </SheetTrigger>
                  <SheetContent side="bottom" className="h-[85vh] p-0">
                    <SheetHeader className="border-b-2 border-blue-200 pb-4 mb-4 bg-gradient-to-r from-blue-50 to-indigo-50 p-6">
                      <SheetTitle className="text-left text-xl font-bold text-blue-900">
                        Filters & Sorting
                      </SheetTitle>
                    </SheetHeader>
                    <div className="px-6 overflow-y-auto max-h-[calc(85vh-120px)]">
                      <EquipmentFilters
                        values={filters}
                        onChange={(newFilters) => {
                          handleFilterChange(newFilters);
                          setMobileFiltersOpen(false);
                        }}
                        onReset={() => {
                          handleFilterReset();
                          setMobileFiltersOpen(false);
                        }}
                      />
                    </div>
                  </SheetContent>
                </Sheet>
              </div>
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
                      Showing {equipment.length} of {pagination?.totalItems ?? 0} results
                    </p>
                  </div>
                  <EquipmentGrid
                    equipment={equipment}
                    onAddToComparison={handleAddToComparison}
                    comparisonIds={comparisonIds}
                  />
                  <Pagination
                    currentPage={currentPage}
                    totalPages={Math.ceil((pagination?.totalItems ?? 0) / (pagination?.pageSize ?? 5))}
                    onPageChange={handlePageChange}
                  />
                </>
              )}
            </main>
          </div>
        </div>
      </div>
    </ProtectedRoute>
  );
}
