"use client";

import { useForm } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";
import {
  equipmentFormSchema,
  type EquipmentFormValues,
} from "../schemas/equipment-schema";
import { Button } from "@/components/ui/button";
import {
  Form,
  FormControl,
  FormField,
  FormItem,
  FormLabel,
  FormMessage,
} from "@/components/ui/form";
import { Input } from "@/components/ui/input";
import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "@/components/ui/select";
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card";

export interface EquipmentFormProps {
  defaultValues?: Partial<EquipmentFormValues>;
  onSubmit: (values: EquipmentFormValues) => void;
  isLoading?: boolean;
  submitLabel?: string;
}

export function EquipmentForm({
  defaultValues,
  onSubmit,
  isLoading = false,
  submitLabel = "Submit",
}: EquipmentFormProps) {
  const form = useForm<EquipmentFormValues>({
    resolver: zodResolver(equipmentFormSchema),
    defaultValues: defaultValues || {
      ramValue: 8,
      ramUnit: "GB",
      storageValue: 1,
      storageUnit: "TB",
      storageType: "SSD",
      usb2Count: 0,
      usb3Count: 0,
      usbCCount: 0,
      weightValue: 5,
      weightUnit: "Kg",
      psuWatts: 500,
      processorName: "",
      graphicsCardName: "",
    },
  });

  return (
    <Form {...form}>
      <form onSubmit={form.handleSubmit(onSubmit)} className="space-y-6">
        <div className="grid grid-cols-1 lg:grid-cols-2 gap-6">
          {/* RAM Section */}
          <Card className="border-2 border-blue-200">
            <CardHeader className="bg-gradient-to-r from-blue-50 to-indigo-50">
              <CardTitle className="text-blue-900 font-bold">
                Memory (RAM)
              </CardTitle>
            </CardHeader>
            <CardContent className="grid grid-cols-2 gap-4 pt-6">
              <FormField
                control={form.control}
                name="ramValue"
                render={({ field }) => (
                  <FormItem>
                    <FormLabel className="font-bold text-blue-700">
                      RAM Value
                    </FormLabel>
                    <FormControl>
                      <Input
                        type="number"
                        placeholder="8"
                        {...field}
                        onChange={(e) => field.onChange(Number(e.target.value))}
                        className="border-2"
                      />
                    </FormControl>
                    <FormMessage />
                  </FormItem>
                )}
              />
              <FormField
                control={form.control}
                name="ramUnit"
                render={({ field }) => (
                  <FormItem>
                    <FormLabel className="font-bold text-blue-700">
                      RAM Unit
                    </FormLabel>
                    <Select
                      onValueChange={field.onChange}
                      value={field.value || "GB"}
                    >
                      <FormControl>
                        <SelectTrigger>
                          <SelectValue placeholder="Select unit" />
                        </SelectTrigger>
                      </FormControl>
                      <SelectContent>
                        <SelectItem value="GB">GB</SelectItem>
                        <SelectItem value="MB">MB</SelectItem>
                      </SelectContent>
                    </Select>
                    <FormMessage />
                  </FormItem>
                )}
              />
            </CardContent>
          </Card>

          {/* Storage Section */}
          <Card className="border-2 border-blue-200">
            <CardHeader className="bg-gradient-to-r from-blue-50 to-indigo-50">
              <CardTitle className="text-blue-900 font-bold">Storage</CardTitle>
            </CardHeader>
            <CardContent className="grid grid-cols-3 gap-4 pt-6">
              <FormField
                control={form.control}
                name="storageValue"
                render={({ field }) => (
                  <FormItem>
                    <FormLabel className="font-bold text-blue-700">
                      Storage Value
                    </FormLabel>
                    <FormControl>
                      <Input
                        type="number"
                        placeholder="1"
                        {...field}
                        onChange={(e) => field.onChange(Number(e.target.value))}
                        className="border-2"
                      />
                    </FormControl>
                    <FormMessage />
                  </FormItem>
                )}
              />
              <FormField
                control={form.control}
                name="storageUnit"
                render={({ field }) => (
                  <FormItem>
                    <FormLabel className="font-bold text-blue-700">
                      Storage Unit
                    </FormLabel>
                    <Select
                      onValueChange={field.onChange}
                      value={field.value || "TB"}
                    >
                      <FormControl>
                        <SelectTrigger>
                          <SelectValue placeholder="Select unit" />
                        </SelectTrigger>
                      </FormControl>
                      <SelectContent>
                        <SelectItem value="GB">GB</SelectItem>
                        <SelectItem value="TB">TB</SelectItem>
                      </SelectContent>
                    </Select>
                    <FormMessage />
                  </FormItem>
                )}
              />
              <FormField
                control={form.control}
                name="storageType"
                render={({ field }) => (
                  <FormItem>
                    <FormLabel className="font-bold text-blue-700">
                      Storage Type
                    </FormLabel>
                    <Select
                      onValueChange={field.onChange}
                      value={field.value || "SSD"}
                    >
                      <FormControl>
                        <SelectTrigger>
                          <SelectValue placeholder="Select type" />
                        </SelectTrigger>
                      </FormControl>
                      <SelectContent>
                        <SelectItem value="SSD">SSD</SelectItem>
                        <SelectItem value="HDD">HDD</SelectItem>
                        <SelectItem value="SDD">SDD</SelectItem>
                      </SelectContent>
                    </Select>
                    <FormMessage />
                  </FormItem>
                )}
              />
            </CardContent>
          </Card>
        </div>

        {/* USB Ports Section */}
        <Card className="border-2 border-blue-200">
          <CardHeader className="bg-gradient-to-r from-blue-50 to-indigo-50">
            <CardTitle className="text-blue-900 font-bold">USB Ports</CardTitle>
          </CardHeader>
          <CardContent className="grid grid-cols-3 gap-4 pt-6">
            <FormField
              control={form.control}
              name="usb2Count"
              render={({ field }) => (
                <FormItem>
                  <FormLabel className="font-bold text-blue-700">
                    USB 2.0 Count
                  </FormLabel>
                  <FormControl>
                    <Input
                      type="number"
                      placeholder="0"
                      value={field.value ?? 0}
                      onChange={(e) =>
                        field.onChange(
                          e.target.value === "" ? 0 : Number(e.target.value),
                        )
                      }
                      className="border-2"
                    />
                  </FormControl>
                  <FormMessage />
                </FormItem>
              )}
            />
            <FormField
              control={form.control}
              name="usb3Count"
              render={({ field }) => (
                <FormItem>
                  <FormLabel className="font-bold text-blue-700">
                    USB 3.0 Count
                  </FormLabel>
                  <FormControl>
                    <Input
                      type="number"
                      placeholder="0"
                      value={field.value ?? 0}
                      onChange={(e) =>
                        field.onChange(
                          e.target.value === "" ? 0 : Number(e.target.value),
                        )
                      }
                      className="border-2"
                    />
                  </FormControl>
                  <FormMessage />
                </FormItem>
              )}
            />
            <FormField
              control={form.control}
              name="usbCCount"
              render={({ field }) => (
                <FormItem>
                  <FormLabel className="font-bold text-blue-700">
                    USB-C Count
                  </FormLabel>
                  <FormControl>
                    <Input
                      type="number"
                      placeholder="0"
                      value={field.value ?? 0}
                      onChange={(e) =>
                        field.onChange(
                          e.target.value === "" ? 0 : Number(e.target.value),
                        )
                      }
                      className="border-2"
                    />
                  </FormControl>
                  <FormMessage />
                </FormItem>
              )}
            />
          </CardContent>
        </Card>

        <div className="grid grid-cols-1 lg:grid-cols-2 gap-6">
          {/* Weight & PSU Section */}
          <Card className="border-2 border-blue-200">
            <CardHeader className="bg-gradient-to-r from-blue-50 to-indigo-50">
              <CardTitle className="text-blue-900 font-bold">
                Weight & Power
              </CardTitle>
            </CardHeader>
            <CardContent className="grid grid-cols-2 gap-4 pt-6">
              <FormField
                control={form.control}
                name="weightValue"
                render={({ field }) => (
                  <FormItem className="col-span-1">
                    <FormLabel className="font-bold text-blue-700">
                      Weight Value
                    </FormLabel>
                    <FormControl>
                      <Input
                        type="number"
                        step="0.01"
                        placeholder="5.0"
                        {...field}
                        onChange={(e) => field.onChange(Number(e.target.value))}
                        className="border-2"
                      />
                    </FormControl>
                    <FormMessage />
                  </FormItem>
                )}
              />
              <FormField
                control={form.control}
                name="weightUnit"
                render={({ field }) => (
                  <FormItem className="col-span-1">
                    <FormLabel className="font-bold text-blue-700">
                      Weight Unit
                    </FormLabel>
                    <Select
                      onValueChange={field.onChange}
                      value={field.value || "Kg"}
                    >
                      <FormControl>
                        <SelectTrigger>
                          <SelectValue placeholder="Select unit" />
                        </SelectTrigger>
                      </FormControl>
                      <SelectContent>
                        <SelectItem value="Kg">Kg</SelectItem>
                        <SelectItem value="Lb">Lb</SelectItem>
                      </SelectContent>
                    </Select>
                    <FormMessage />
                  </FormItem>
                )}
              />
              <FormField
                control={form.control}
                name="psuWatts"
                render={({ field }) => (
                  <FormItem className="col-span-2">
                    <FormLabel className="font-bold text-blue-700">
                      PSU Watts
                    </FormLabel>
                    <FormControl>
                      <Input
                        type="number"
                        placeholder="500"
                        {...field}
                        onChange={(e) => field.onChange(Number(e.target.value))}
                        className="border-2"
                      />
                    </FormControl>
                    <FormMessage />
                  </FormItem>
                )}
              />
            </CardContent>
          </Card>

          {/* Components Section */}
          <Card className="border-2 border-blue-200">
            <CardHeader className="bg-gradient-to-r from-blue-50 to-indigo-50">
              <CardTitle className="text-blue-900 font-bold">
                Components
              </CardTitle>
            </CardHeader>
            <CardContent className="space-y-4 pt-6">
              <FormField
                control={form.control}
                name="processorName"
                render={({ field }) => (
                  <FormItem>
                    <FormLabel className="font-bold text-blue-700">
                      Processor
                    </FormLabel>
                    <FormControl>
                      <Input
                        placeholder="Intel Core i7-6700K 4GHz"
                        {...field}
                        className="border-2"
                      />
                    </FormControl>
                    <FormMessage />
                  </FormItem>
                )}
              />
              <FormField
                control={form.control}
                name="graphicsCardName"
                render={({ field }) => (
                  <FormItem>
                    <FormLabel className="font-bold text-blue-700">
                      Graphics Card
                    </FormLabel>
                    <FormControl>
                      <Input
                        placeholder="NVIDIA GeForce GTX 1080"
                        {...field}
                        className="border-2"
                      />
                    </FormControl>
                    <FormMessage />
                  </FormItem>
                )}
              />
            </CardContent>
          </Card>
        </div>

        {/* Submit Button */}
        <div className="flex justify-end gap-4">
          <Button
            type="submit"
            disabled={isLoading}
            className="bg-gradient-to-r from-blue-600 to-indigo-600 hover:from-blue-700 hover:to-indigo-700 text-white font-semibold shadow-lg hover:scale-[1.02] hover:shadow-xl transition-all cursor-pointer"
          >
            {isLoading ? "Saving..." : submitLabel}
          </Button>
        </div>
      </form>
    </Form>
  );
}
