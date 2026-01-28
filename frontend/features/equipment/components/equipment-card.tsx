import { Equipment } from "@/shared/types/api.types";
import { Card, CardContent } from "@/components/ui/card";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";

export interface EquipmentCardProps {
  equipment: Equipment;
  onAddToComparison?: (equipment: Equipment) => void;
  isInComparison?: boolean;
}

export function EquipmentCard({
  equipment,
  onAddToComparison,
  isInComparison = false,
}: EquipmentCardProps) {
  return (
    <Card className="group overflow-hidden transition-all duration-300 hover:shadow-2xl hover:-translate-y-1 cursor-pointer animate-fade-in-up border-2 border-blue-200 hover:border-blue-400">
      {/* Image Placeholder */}
      <div className="relative aspect-video w-full bg-gradient-to-br from-blue-50 to-indigo-100 overflow-hidden">
        <div className="absolute inset-0 flex items-center justify-center transition-transform duration-300 group-hover:scale-110">
          <svg
            className="h-20 w-20 text-blue-400 transition-colors duration-300 group-hover:text-blue-600"
            fill="none"
            stroke="currentColor"
            viewBox="0 0 24 24"
          >
            <path
              strokeLinecap="round"
              strokeLinejoin="round"
              strokeWidth={1.5}
              d="M9.75 17L9 20l-1 1h8l-1-1-.75-3M3 13h18M5 17h14a2 2 0 002-2V5a2 2 0 00-2-2H5a2 2 0 00-2 2v10a2 2 0 002 2z"
            />
          </svg>
        </div>
        {equipment.performanceScore && (
          <div className="absolute top-3 right-3 animate-scale-in">
            <Badge className="bg-gradient-to-r from-blue-600 to-indigo-600 text-white shadow-lg hover:from-blue-700 hover:to-indigo-700 transition-all font-bold text-sm px-3 py-1">
              Score: {equipment.performanceScore.toFixed(1)}
            </Badge>
          </div>
        )}
        {/* Gradient overlay on hover */}
        <div className="absolute inset-0 bg-gradient-to-t from-black/20 to-transparent opacity-0 group-hover:opacity-100 transition-opacity duration-300" />
      </div>

      <CardContent className="p-6 space-y-4">
        {/* Main Specs - Horizontal Layout */}
        <div className="space-y-3">
          <div className="flex justify-between items-center py-2 border-b-2 border-gray-100">
            <span className="text-sm font-bold text-blue-700">RAM</span>
            <span className="text-sm font-semibold text-gray-900">
              {equipment.ramValue} {equipment.ramUnit}
            </span>
          </div>
          <div className="flex justify-between items-center py-2 border-b-2 border-gray-100">
            <span className="text-sm font-bold text-blue-700">Storage</span>
            <span className="text-sm font-semibold text-gray-900 flex items-center gap-2">
              {equipment.storageValue} {equipment.storageUnit}
              <Badge variant="secondary" className="text-xs">
                {equipment.storageType}
              </Badge>
            </span>
          </div>
          <div className="flex justify-between items-center py-2 border-b-2 border-gray-100">
            <span className="text-sm font-bold text-blue-700">Weight</span>
            <span className="text-sm font-semibold text-gray-900">
              {equipment.weightDisplay}
            </span>
          </div>
          <div className="flex justify-between items-center py-2 border-b-2 border-gray-100">
            <span className="text-sm font-bold text-blue-700">PSU</span>
            <span className="text-sm font-semibold text-gray-900">
              {equipment.psuWatts}W
            </span>
          </div>
        </div>

        {/* Processor & Graphics */}
        <div className="space-y-3 pt-2">
          <div className="flex justify-between items-start gap-3 py-2 border-b border-gray-100">
            <span className="text-xs font-bold text-blue-700 min-w-[50px]">
              CPU
            </span>
            <span
              className="text-xs font-medium text-gray-900 text-right flex-1"
              title={equipment.processorName}
            >
              {equipment.processorName}
            </span>
          </div>
          <div className="flex justify-between items-start gap-3 py-2 border-b border-gray-100">
            <span className="text-xs font-bold text-blue-700 min-w-[50px]">
              GPU
            </span>
            <span
              className="text-xs font-medium text-gray-900 text-right flex-1"
              title={equipment.graphicsCardName}
            >
              {equipment.graphicsCardName}
            </span>
          </div>
        </div>

        {/* USB Ports */}
        <div className="flex flex-wrap gap-2 min-h-[28px] items-start pt-2">
          {equipment.usbCCount > 0 && (
            <Badge variant="secondary" className="text-xs font-semibold">
              {equipment.usbCCount}× USB-C
            </Badge>
          )}
          {equipment.usb3Count > 0 && (
            <Badge variant="secondary" className="text-xs font-semibold">
              {equipment.usb3Count}× USB 3.0
            </Badge>
          )}
          {equipment.usb2Count > 0 && (
            <Badge variant="secondary" className="text-xs font-semibold">
              {equipment.usb2Count}× USB 2.0
            </Badge>
          )}
        </div>

        {/* Action Button - Fixed Position */}
        {onAddToComparison && (
          <Button
            onClick={() => onAddToComparison(equipment)}
            variant={isInComparison ? "secondary" : "default"}
            className={`w-full mt-auto transition-all duration-200 hover:scale-[1.02] hover:shadow-xl font-semibold ${
              !isInComparison
                ? "bg-gradient-to-r from-blue-600 to-indigo-600 hover:from-blue-700 hover:to-indigo-700 text-white shadow-lg"
                : ""
            }`}
            disabled={isInComparison}
          >
            {isInComparison ? (
              <span className="flex items-center gap-2">
                <svg
                  className="h-4 w-4"
                  fill="currentColor"
                  viewBox="0 0 20 20"
                >
                  <path
                    fillRule="evenodd"
                    d="M16.707 5.293a1 1 0 010 1.414l-8 8a1 1 0 01-1.414 0l-4-4a1 1 0 011.414-1.414L8 12.586l7.293-7.293a1 1 0 011.414 0z"
                    clipRule="evenodd"
                  />
                </svg>
                Added to comparison
              </span>
            ) : (
              "Add to compare"
            )}
          </Button>
        )}
      </CardContent>
    </Card>
  );
}
