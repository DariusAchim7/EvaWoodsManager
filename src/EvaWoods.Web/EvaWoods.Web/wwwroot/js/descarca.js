// Descarcă un text ca fișier (de ex. lista de fronturi MDF ca CSV pentru furnizor).
export function descarcaText(numeFisier, continut, tip) {
    // BOM-ul face ca Excel să citească diacriticele corect.
    const blob = new Blob(['﻿' + continut], { type: tip || 'text/csv;charset=utf-8' });
    const url = URL.createObjectURL(blob);
    const a = document.createElement('a');
    a.href = url;
    a.download = numeFisier;
    document.body.appendChild(a);
    a.click();
    a.remove();
    setTimeout(() => URL.revokeObjectURL(url), 1000);
}
