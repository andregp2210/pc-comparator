import { Badge } from '@/components/ui/badge';

export interface WinnerBadgeProps {
  winner: number;
  score1: number;
  score2: number;
}

export function WinnerBadge({ winner, score1, score2 }: WinnerBadgeProps) {
  if (winner === 0) {
    return (
      <div className="flex flex-col items-center gap-4 p-8 bg-gradient-to-r from-gray-50 via-slate-50 to-gray-50 rounded-xl border-2 border-gray-200 animate-scale-in">
        <div className="relative">
          <div className="absolute -inset-1 bg-gradient-to-r from-gray-400 to-slate-400 rounded-full blur opacity-25 animate-pulse"></div>
          <Badge variant="secondary" className="relative text-2xl px-8 py-3 font-bold shadow-lg">
            It's a Tie!
          </Badge>
        </div>
        <p className="text-lg text-gray-700 font-medium">
          Both PCs have equal overall scores ({score1.toFixed(1)})
        </p>
      </div>
    );
  }

  const winnerColor = winner === 1 ? 'from-blue-600 to-indigo-600' : 'from-emerald-600 to-green-600';
  const winnerLabel = winner === 1 ? 'PC 1 Wins!' : 'PC 2 Wins!';
  const scoreDiff = Math.abs(score1 - score2).toFixed(1);
  const winnerScore = winner === 1 ? score1 : score2;
  const loserScore = winner === 1 ? score2 : score1;

  return (
    <div className="flex flex-col items-center gap-6 p-10 bg-gradient-to-br from-blue-50 via-indigo-50 to-purple-50 rounded-2xl border-2 border-blue-200 shadow-2xl animate-fade-in-up">
      <div className="relative">
        <div className={`absolute -inset-2 bg-gradient-to-r ${winnerColor} rounded-full blur-lg opacity-40 animate-pulse`}></div>
        <Badge className={`relative bg-gradient-to-r ${winnerColor} text-white text-4xl px-12 py-4 font-black shadow-2xl border-2 border-white/20`}>
          🏆 {winnerLabel}
        </Badge>
      </div>

      <div className="text-center space-y-2">
        <p className="text-2xl font-bold text-gray-900">
          Overall Score: <span className="text-blue-600">{winnerScore.toFixed(1)}</span> vs{' '}
          <span className="text-gray-500">{loserScore.toFixed(1)}</span>
        </p>
        <p className="text-lg text-gray-600 font-medium">
          Winning margin: <span className="text-green-600 font-bold">+{scoreDiff} points</span>
        </p>
      </div>
    </div>
  );
}
