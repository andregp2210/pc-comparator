"use client";

import { useRouter } from "next/navigation";
import { LoginForm } from "@/features/auth/components";
import { useLogin } from "@/features/auth/hooks/use-login";
import {
  Card,
  CardContent,
  CardDescription,
  CardHeader,
  CardTitle,
} from "@/components/ui/card";

export default function LoginPage() {
  const router = useRouter();
  const { login, isLoading, error } = useLogin();

  function handleSubmit(email: string, password: string) {
    login({ email, password });
  }

  const errorMessage = error
    ? (error as any).response?.data?.error?.message || "Invalid credentials"
    : undefined;

  return (
    <div className="flex min-h-screen items-center justify-center bg-gray-50 px-4">
      <Card className="w-full max-w-md">
        <CardHeader className="space-y-1">
          <CardTitle className="text-2xl font-bold">PC Comparator</CardTitle>
          <CardDescription>
            Sign in to your account to compare equipment
          </CardDescription>
        </CardHeader>
        <CardContent>
          <LoginForm
            onSubmit={handleSubmit}
            isLoading={isLoading}
            error={errorMessage}
          />

          <div className="mt-6 space-y-2 text-sm text-gray-600">
            <p className="font-medium">Demo credentials:</p>
            <div className="space-y-1 rounded-md bg-gray-50 p-3">
              <p>Admin: admin@pccomparator.com / Admin123!</p>
              <p>User: user@pccomparator.com / User123!</p>
            </div>
          </div>
        </CardContent>
      </Card>
    </div>
  );
}
