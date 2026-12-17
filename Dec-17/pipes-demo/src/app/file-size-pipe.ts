import { Pipe, PipeTransform } from '@angular/core';

@Pipe({
  name: 'fileSize'
})
export class FileSizePipe implements PipeTransform {

  transform(bytes: number): string {

    if (!Number.isFinite(bytes) || bytes < 0)
      return 'Invalid Size';

    if (bytes < 1024)
      return bytes + ' B';

    if (bytes < 1024 ** 2)
      return (bytes / 1024).toFixed(2) + ' KB';

    if (bytes < 1024 ** 3)
      return (bytes / 1024 ** 2).toFixed(2) + ' MB';

    return (bytes / 1024 ** 3).toFixed(2) + ' GB';
  }
}