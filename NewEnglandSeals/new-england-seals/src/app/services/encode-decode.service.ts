import { Service } from '@angular/core';

@Service()
export class EncodeDecodeService {

    encodeString(input: string): string {
        const escapeMap: Record<string, string> = {
            '&': '&amp;',
            '<': '&lt;',
            '>': '&gt;',
            '"': '&quot;',
            "'": '&#39;',
        };

        return input.replace(/[&<>"']/g, (char) => escapeMap[char]);
    }

}
