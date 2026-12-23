import * as XLSX from 'xlsx';

export async function ConvertXlsToXlsxAsync(file: File): Promise<File> {
  const fileName = file.name;
  const lowerName = fileName.toLowerCase();

  if (!lowerName.endsWith('.xls') || lowerName.endsWith('.xlsx') || lowerName.endsWith('.xlsm')) {
    return file;
  }

  const arrayBuffer = await file.arrayBuffer();
  const workbook = XLSX.read(arrayBuffer, { type: 'array' });
  const xlsxBuffer = XLSX.write(workbook, { bookType: 'xlsx', type: 'array' });
  const newFileName = fileName.replace(/\.xls$/i, '.xlsx');

  return new File([xlsxBuffer], newFileName, {
    type: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet'
  });
}

export function FormatCuttingRow(row: any): any {
  if (!row) {
    return row;
  }

  const twoDecimalFields = ['CCH1', 'CCW1', 'ICH1', 'ICW1', 'Diameter', 'CCH2', 'CCW2', 'ICH2', 'ICW2'];
  for (const field of twoDecimalFields) {
    if (row[field] != null && row[field] !== '') {
      const numberValue = Number(row[field]);
      row[field] = (!isNaN(numberValue) && numberValue !== 0) ? numberValue.toFixed(2) : '';
    } else {
      row[field] = '';
    }
  }

  const oneDecimalFields = ['Strip1', 'Strip2'];
  for (const field of oneDecimalFields) {
    if (row[field] != null && row[field] !== '') {
      const numberValue = Number(row[field]);
      row[field] = (!isNaN(numberValue) && numberValue !== 0) ? numberValue.toFixed(1) : '';
    } else {
      row[field] = '';
    }
  }

  const integerFields = ['Quantity', 'BundleSize', 'Length'];
  for (const field of integerFields) {
    if (row[field] != null && row[field] !== '') {
      const numberValue = Number(row[field]);
      row[field] = (!isNaN(numberValue) && numberValue !== 0) ? Math.round(numberValue).toString() : '';
    } else {
      row[field] = '';
    }
  }

  return row;
}
