"use client";

import { useRouter } from "next/navigation";
import { ProtectedRoute } from "@/features/auth/components";
import { useComparisonStore } from "@/features/comparison/store/comparison-store";
import { useCompare } from "@/features/comparison/hooks/use-compare";
import {
  ComparisonView,
  CategoryBreakdown,
  WinnerBadge,
} from "@/features/comparison/components";
import { Spinner } from "@/components/ui/spinner";
import { Button } from "@/components/ui/button";
import { Card, CardContent } from "@/components/ui/card";
import { useEffect } from "react";

export default function ComparePage() {
  const router = useRouter();
  const { slot1, slot2, canCompare } = useComparisonStore();

  const { result: data, isLoading, error, compare } = useCompare();

  useEffect(() => {
    if (!canCompare) {
      router.push("/equipment");
      return;
    }

    if (slot1 && slot2) {
      compare({
        equipment1Id: slot1.id,
        equipment2Id: slot2.id,
      });
    }
  }, [slot1, slot2, canCompare, router, compare]);

  if (!canCompare) {
    return null;
  }

  return (
    <ProtectedRoute>
      <div className="min-h-screen bg-gray-50 pb-20">
        <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
          {/* Header */}
          <div className="mb-8 flex items-center justify-between">
            <div>
              <h1 className="text-3xl font-bold text-gray-900">
                Comparison Results
              </h1>
              <p className="mt-2 text-gray-600">
                Detailed comparison of your selected equipment
              </p>
            </div>
            <Button
              variant="ghost"
              onClick={() => router.push("/equipment")}
              className="hover:cursor-pointer hover:opacity-70"
            >
              ← Back to catalog
            </Button>
          </div>

          {isLoading && (
            <div className="flex justify-center items-center py-16">
              <Spinner size="lg" />
            </div>
          )}

          {error && (
            <div className="rounded-md bg-red-50 p-4">
              <p className="text-sm text-red-800">
                Failed to compare equipment. Please try again.
              </p>
            </div>
          )}

          {data && slot1 && slot2 && (
            <div className="space-y-8">
              {/* Winner Badge */}
              <WinnerBadge
                winner={data.winner}
                score1={data.overallScores.equipment1}
                score2={data.overallScores.equipment2}
              />

              {/* Recommendation */}
              {data.recommendation && (
                <Card>
                  <CardContent className="pt-6">
                    <div className="flex items-start gap-3">
                      <svg
                        className="h-5 w-5 text-blue-600 mt-0.5"
                        fill="none"
                        stroke="currentColor"
                        viewBox="0 0 24 24"
                      >
                        <path
                          strokeLinecap="round"
                          strokeLinejoin="round"
                          strokeWidth={2}
                          d="M13 16h-1v-4h-1m1-4h.01M21 12a9 9 0 11-18 0 9 9 0 0118 0z"
                        />
                      </svg>
                      <div>
                        <h3 className="font-medium text-gray-900">
                          Recommendation
                        </h3>
                        <p className="mt-1 text-sm text-gray-600">
                          {data.recommendation}
                        </p>
                      </div>
                    </div>
                  </CardContent>
                </Card>
              )}

              {/* Equipment Comparison */}
              <ComparisonView equipment1={slot1} equipment2={slot2} />

              {/* Category Breakdown */}
              <CategoryBreakdown breakdown={data.breakdown} />
            </div>
          )}
        </div>
      </div>
    </ProtectedRoute>
  );
}
