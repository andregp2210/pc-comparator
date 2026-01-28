import { Equipment } from "@/shared/types/api.types";
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card";
import { Badge } from "@/components/ui/badge";
import { Separator } from "@/components/ui/separator";

export interface ComparisonViewProps {
  equipment1: Equipment;
  equipment2: Equipment;
}

export function ComparisonView({
  equipment1,
  equipment2,
}: ComparisonViewProps) {
  return (
    <div className="grid grid-cols-1 md:grid-cols-2 gap-8">
      {/* Equipment 1 - Slides in from left */}
      <Card className="border-2 border-blue-200 shadow-xl animate-slide-in-left">
        <CardHeader className="bg-gradient-to-r from-blue-50 to-indigo-50 border-b-2 border-blue-100">
          <div className="flex items-center justify-between">
            <CardTitle className="text-2xl font-bold text-blue-900">
              PC 1
            </CardTitle>
            {equipment1.performanceScore && (
              <Badge className="bg-gradient-to-r from-blue-600 to-indigo-600 text-white text-lg px-4 py-1.5 shadow-lg">
                Score: {equipment1.performanceScore.toFixed(1)}
              </Badge>
            )}
          </div>
        </CardHeader>
        <CardContent className="pt-6 space-y-6">
          {/* Image Placeholder */}
          <div className="relative aspect-square w-full bg-gradient-to-br from-blue-100 via-indigo-100 to-blue-200 rounded-xl overflow-hidden shadow-inner">
            <div className="absolute inset-0 flex items-center justify-center">
              <svg
                className="h-40 w-40 text-blue-400"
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
            <div className="absolute top-0 left-0 w-full h-1 bg-gradient-to-r from-blue-500 to-indigo-500"></div>
          </div>

          <Separator className="my-4" />

          <SpecList equipment={equipment1} color="blue" />
        </CardContent>
      </Card>

      {/* Equipment 2 - Slides in from right */}
      <Card className="border-2 border-emerald-200 shadow-xl animate-slide-in-right">
        <CardHeader className="bg-gradient-to-r from-emerald-50 to-green-50 border-b-2 border-emerald-100">
          <div className="flex items-center justify-between">
            <CardTitle className="text-2xl font-bold text-emerald-900">
              PC 2
            </CardTitle>
            {equipment2.performanceScore && (
              <Badge className="bg-gradient-to-r from-emerald-600 to-green-600 text-white text-lg px-4 py-1.5 shadow-lg">
                Score: {equipment2.performanceScore.toFixed(1)}
              </Badge>
            )}
          </div>
        </CardHeader>
        <CardContent className="pt-6 space-y-6">
          {/* Image Placeholder */}
          <div className="relative aspect-square w-full bg-gradient-to-br from-emerald-100 via-green-100 to-emerald-200 rounded-xl overflow-hidden shadow-inner">
            <div className="absolute inset-0 flex items-center justify-center">
              <svg
                className="h-40 w-40 text-emerald-400"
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
            <div className="absolute top-0 left-0 w-full h-1 bg-gradient-to-r from-emerald-500 to-green-500"></div>
          </div>

          <Separator className="my-4" />

          <SpecList equipment={equipment2} color="emerald" />
        </CardContent>
      </Card>
    </div>
  );
}

function SpecList({
  equipment,
  color,
}: {
  equipment: Equipment;
  color: "blue" | "emerald";
}) {
  const accentColor = color === "blue" ? "text-blue-700" : "text-emerald-700";

  return (
    <dl className="space-y-4">
      <SpecItem
        label="RAM"
        value={`${equipment.ramValue} ${equipment.ramUnit}`}
        accentColor={accentColor}
      />
      <SpecItem
        label="Storage"
        value={`${equipment.storageValue} ${equipment.storageUnit} ${equipment.storageType}`}
        accentColor={accentColor}
      />
      <SpecItem
        label="Weight"
        value={equipment.weightDisplay}
        accentColor={accentColor}
      />
      <SpecItem
        label="PSU"
        value={`${equipment.psuWatts}W`}
        accentColor={accentColor}
      />
      <SpecItem
        label="Processor"
        value={equipment.processorName}
        accentColor={accentColor}
      />
      <SpecItem
        label="Graphics Card"
        value={equipment.graphicsCardName}
        accentColor={accentColor}
      />
      <SpecItem
        label="USB Ports"
        value={
          <div className="flex flex-wrap gap-1.5">
            {equipment.usbCCount > 0 && (
              <Badge variant="secondary" className="text-xs">
                {equipment.usbCCount}× USB-C
              </Badge>
            )}
            {equipment.usb3Count > 0 && (
              <Badge variant="secondary" className="text-xs">
                {equipment.usb3Count}× USB 3.0
              </Badge>
            )}
            {equipment.usb2Count > 0 && (
              <Badge variant="secondary" className="text-xs">
                {equipment.usb2Count}× USB 2.0
              </Badge>
            )}
          </div>
        }
        accentColor={accentColor}
      />
    </dl>
  );
}

function SpecItem({
  label,
  value,
  accentColor,
}: {
  label: string;
  value: React.ReactNode;
  accentColor: string;
}) {
  return (
    <div className="flex justify-between items-start gap-6 py-2 border-b border-gray-100 last:border-0">
      <dt className={`text-sm font-bold ${accentColor} min-w-[120px]`}>
        {label}
      </dt>
      <dd className="text-sm font-medium text-gray-900 text-right flex-1">
        {value}
      </dd>
    </div>
  );
}
