import { ComparisonBreakdown } from '@/shared/types/api.types';
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card';
import { Badge } from '@/components/ui/badge';
import { ScoreBar } from './score-bar';

export interface CategoryBreakdownProps {
  breakdown: ComparisonBreakdown;
}

const categoryLabels: Record<keyof ComparisonBreakdown, string> = {
  ram: 'RAM',
  storage: 'Storage',
  weight: 'Weight',
  usbPorts: 'USB Ports',
  psu: 'PSU',
};

export function CategoryBreakdown({ breakdown }: CategoryBreakdownProps) {
  return (
    <Card>
      <CardHeader>
        <CardTitle>Category Breakdown</CardTitle>
      </CardHeader>
      <CardContent className="space-y-6">
        {Object.entries(breakdown).map(([key, value]) => {
          const categoryKey = key as keyof ComparisonBreakdown;
          const label = categoryLabels[categoryKey];

          return (
            <div key={key} className="space-y-2">
              <ScoreBar
                label={label}
                score1={value.equipment1Score}
                score2={value.equipment2Score}
              />
              <div className="flex items-center justify-between text-sm">
                <div className="flex items-center gap-2">
                  {value.winner === 1 && (
                    <Badge variant="default" className="bg-blue-600">Winner</Badge>
                  )}
                  {value.winner === 2 && (
                    <Badge variant="default" className="bg-green-600">Winner</Badge>
                  )}
                  {value.winner === 0 && (
                    <Badge variant="secondary">Tie</Badge>
                  )}
                </div>
                <span className="text-gray-600">{value.difference}</span>
              </div>
            </div>
          );
        })}
      </CardContent>
    </Card>
  );
}
