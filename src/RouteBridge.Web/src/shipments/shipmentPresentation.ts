export const shipmentStatusNames = [
  'Draft',
  'Ready for assignment',
  'Assigned',
  'In transit',
  'Delivered',
  'Ready to invoice',
  'Invoiced',
  'Cancelled',
]

export const equipmentNames = ['Dry van', 'Refrigerated', 'Flatbed']

export const formatMoney = (amount: number) =>
  new Intl.NumberFormat('en-US', {
    style: 'currency',
    currency: 'USD',
    maximumFractionDigits: 0,
  }).format(amount)
