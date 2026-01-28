import { Progress } from '@/components/ui/progress';

export interface ScoreBarProps {
  score1: number;
  score2: number;
  label: string;
}

export function ScoreBar({ score1, score2, label }: ScoreBarProps) {
  const maxScore = Math.max(score1, score2);
  const percentage1 = maxScore > 0 ? (score1 / maxScore) * 100 : 0;
  const percentage2 = maxScore > 0 ? (score2 / maxScore) * 100 : 0;

  return (
    <div className="space-y-2">
      <div className="flex items-center justify-between text-sm">
        <span className="font-medium text-gray-700">{label}</span>
      </div>
      <div className="grid grid-cols-2 gap-4">
        <div className="space-y-1">
          <div className="flex items-center justify-between text-xs">
            <span className="text-blue-600 font-medium">PC 1</span>
            <span className="text-gray-600">{score1.toFixed(1)}</span>
          </div>
          <Progress value={percentage1} className="h-2 bg-blue-100" />
        </div>
        <div className="space-y-1">
          <div className="flex items-center justify-between text-xs">
            <span className="text-green-600 font-medium">PC 2</span>
            <span className="text-gray-600">{score2.toFixed(1)}</span>
          </div>
          <Progress value={percentage2} className="h-2 bg-green-100" />
        </div>
      </div>
    </div>
  );
}
