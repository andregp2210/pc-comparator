import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "@/components/ui/select";

export interface FilterValues {
  minRAM?: string;
  maxRAM?: string;
  storageType?: string;
  minWeight?: string;
  maxWeight?: string;
  sortBy?:
    | "ramInGB"
    | "storageInGB"
    | "weightInKg"
    | "performanceScore"
    | "createdAt";
  sortOrder?: "asc" | "desc";
}

export interface EquipmentFiltersProps {
  values: FilterValues;
  onChange: (values: FilterValues) => void;
  onReset: () => void;
}

export function EquipmentFilters({
  values,
  onChange,
  onReset,
}: EquipmentFiltersProps) {
  function updateFilter(key: keyof FilterValues, value: string) {
    onChange({ ...values, [key]: value });
  }

  return (
    <div className="bg-white p-6 rounded-lg border-2 border-blue-200 shadow-lg space-y-6">
      <div className="flex items-center justify-between">
        <h3 className="text-lg font-bold text-blue-900">Filters</h3>
        <Button
          variant="ghost"
          size="sm"
          onClick={onReset}
          className="hover:bg-blue-50 hover:text-blue-900 font-semibold transition-colors hover:cursor-pointer"
        >
          Reset
        </Button>
      </div>

      <div className="space-y-4">
        {/* RAM Filters */}
        <div className="space-y-2">
          <Label className="text-sm font-bold text-blue-700">RAM (GB)</Label>
          <div className="grid grid-cols-2 gap-2">
            <div>
              <Input
                type="number"
                min={0}
                max={128}
                placeholder="Min"
                value={values.minRAM || ""}
                onChange={(e) => updateFilter("minRAM", e.target.value)}
                className="border-2"
              />
            </div>
            <div>
              <Input
                type="number"
                min={0}
                max={128}
                placeholder="Max"
                value={values.maxRAM || ""}
                onChange={(e) => updateFilter("maxRAM", e.target.value)}
                className="border-2"
              />
            </div>
          </div>
        </div>

        {/* Storage Type */}
        <div className="space-y-2">
          <Label className="text-sm font-bold text-blue-700">
            Storage Type
          </Label>
          <Select
            value={values.storageType || "all"}
            onValueChange={(value) =>
              updateFilter("storageType", value === "all" ? "" : value)
            }
          >
            <SelectTrigger>
              <SelectValue placeholder="All types" />
            </SelectTrigger>
            <SelectContent>
              <SelectItem value="all">All types</SelectItem>
              <SelectItem value="SSD">SSD</SelectItem>
              <SelectItem value="HDD">HDD</SelectItem>
              <SelectItem value="SDD">SDD</SelectItem>
            </SelectContent>
          </Select>
        </div>

        {/* Weight Filters */}
        <div className="space-y-2">
          <Label className="text-sm font-bold text-blue-700">Weight (kg)</Label>
          <div className="grid grid-cols-2 gap-2">
            <div>
              <Input
                type="number"
                placeholder="Min"
                min={0}
                max={20}
                value={values.minWeight || ""}
                onChange={(e) => updateFilter("minWeight", e.target.value)}
                className="border-2"
              />
            </div>
            <div>
              <Input
                type="number"
                placeholder="Max"
                min={0}
                max={20}
                value={values.maxWeight || ""}
                onChange={(e) => updateFilter("maxWeight", e.target.value)}
                className="border-2"
              />
            </div>
          </div>
        </div>

        {/* Sort By */}
        <div className="space-y-2">
          <Label className="text-sm font-bold text-blue-700">Sort By</Label>
          <Select
            value={values.sortBy || "performanceScore"}
            onValueChange={(value) => updateFilter("sortBy", value)}
          >
            <SelectTrigger>
              <SelectValue />
            </SelectTrigger>
            <SelectContent>
              <SelectItem value="performanceScore">
                Performance Score
              </SelectItem>
              <SelectItem value="ramInGB">RAM</SelectItem>
              <SelectItem value="storageInGB">Storage</SelectItem>
              <SelectItem value="weightInKg">Weight</SelectItem>
              <SelectItem value="createdAt">Date Added</SelectItem>
            </SelectContent>
          </Select>
        </div>

        {/* Sort Order */}
        <div className="space-y-2">
          <Label className="text-sm font-bold text-blue-700">Order</Label>
          <Select
            value={values.sortOrder || "desc"}
            onValueChange={(value) => updateFilter("sortOrder", value)}
          >
            <SelectTrigger>
              <SelectValue />
            </SelectTrigger>
            <SelectContent>
              <SelectItem value="desc">Descending</SelectItem>
              <SelectItem value="asc">Ascending</SelectItem>
            </SelectContent>
          </Select>
        </div>
      </div>
    </div>
  );
}
