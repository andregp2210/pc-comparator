import { z } from "zod";

export const equipmentFormSchema = z.object({
  ramValue: z
    .number()
    .positive("RAM value must be positive")
    .int("RAM value must be an integer"),
  ramUnit: z.enum(["GB", "MB"], "RAM unit is required"),
  storageValue: z
    .number()
    .positive("Storage value must be positive")
    .int("Storage value must be an integer"),
  storageUnit: z.enum(["GB", "TB"], "Storage unit is required"),
  storageType: z.enum(["SSD", "HDD", "SDD"], "Storage type is required"),
  usb2Count: z
    .number()
    .int("USB 2.0 count must be an integer")
    .min(0, "USB 2.0 count cannot be negative"),
  usb3Count: z
    .number()
    .int("USB 3.0 count must be an integer")
    .min(0, "USB 3.0 count cannot be negative"),
  usbCCount: z
    .number()
    .int("USB-C count must be an integer")
    .min(0, "USB-C count cannot be negative"),
  weightValue: z.number().positive("Weight value must be positive"),
  weightUnit: z.enum(["Kg", "Lb"], "Weight unit is required"),
  psuWatts: z
    .number()
    .positive("PSU watts must be positive")
    .int("PSU watts must be an integer"),
  processorName: z
    .string()
    .min(1, "Processor name is required")
    .max(100, "Processor name is too long"),
  graphicsCardName: z
    .string()
    .min(1, "Graphics card name is required")
    .max(100, "Graphics card name is too long"),
});

export type EquipmentFormValues = z.infer<typeof equipmentFormSchema>;
