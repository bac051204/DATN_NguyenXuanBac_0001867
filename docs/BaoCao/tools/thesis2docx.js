// Builds the thesis .docx in the layout of the provided HUCE sample:
// bordered cover page; front matter (task forms, summary, TOC, list of figures, list of tables, preface)
// with a running header and no page numbers; main matter numbered from 1.
// Figures/tables are numbered with Word SEQ fields so the lists of figures/tables are real Word TOC fields.
// Usage: node thesis2docx.js main.md output.docx "Header text"
const fs = require('fs');
const path = require('path');
const {
  Document, Packer, Paragraph, TextRun, HeadingLevel, AlignmentType, Table, TableRow, TableCell,
  WidthType, ShadingType, BorderStyle, PageNumber, Footer, Header, TableOfContents, LevelFormat,
  SequentialIdentifier, NumberFormat, VerticalAlign,
} = require('docx');

const [, , input, output, headerText] = process.argv;

// Expand <!-- include: file --> recursively.
function load(file) {
  const dir = path.dirname(file);
  return fs.readFileSync(file, 'utf8').replace(/\r\n/g, '\n').split('\n').flatMap(line => {
    const m = line.trim().match(/^<!-- include: (.+?) -->$/);
    return m ? load(path.join(dir, m[1])) : [line];
  });
}
const lines = load(input);

const FONT = 'Times New Roman';
const BODY = 26;                         // 13 pt
const LINE = 360;                        // 1.5 lines
const TEXT_WIDTH = 11906 - 1701 - 1134;  // A4 minus left 3 cm / right 2 cm
const MONO = 'Consolas';
const NONE = { style: BorderStyle.NONE, size: 0, color: 'FFFFFF' };
const LINEB = { style: BorderStyle.SINGLE, size: 4, color: '000000' };

function runs(text, base = {}) {
  const out = [];
  const re = /(\*\*[^*]+\*\*|`[^`]+`|\*[^*\s][^*]*\*)/g;
  let last = 0, m;
  while ((m = re.exec(text))) {
    if (m.index > last) out.push(new TextRun({ text: text.slice(last, m.index), ...base }));
    const t = m[0];
    if (t.startsWith('**')) out.push(new TextRun({ ...base, text: t.slice(2, -2), bold: true }));
    else if (t.startsWith('`')) out.push(new TextRun({ ...base, text: t.slice(1, -1), font: MONO, size: (base.size || BODY) - 4 }));
    else out.push(new TextRun({ ...base, text: t.slice(1, -1), italics: true }));
    last = m.index + t.length;
  }
  if (last < text.length) out.push(new TextRun({ text: text.slice(last), ...base }));
  return out.length ? out : [new TextRun({ text: '', ...base })];
}

const body = (text) => new Paragraph({
  alignment: AlignmentType.JUSTIFIED, indent: { firstLine: 567 },
  spacing: { before: 0, after: 120, line: LINE }, children: runs(text),
});
const aligned = (text, alignment, bold = false) => new Paragraph({
  alignment, spacing: { before: 60, after: 60, line: LINE }, children: runs(text, bold ? { bold: true } : {}),
});

function caption(label, title, keepNext = false) {
  return new Paragraph({
    style: 'Caption', alignment: AlignmentType.CENTER, keepNext,
    spacing: { before: 60, after: 200 },
    children: [
      new TextRun({ text: `${label} `, italics: true }),
      new SequentialIdentifier(label),
      new TextRun({ text: `: ${title}`, italics: true }),
    ],
  });
}

function figure(title, source) {
  const note = source === 'ảnh chụp ứng dụng'
    ? '[Chèn ảnh chụp màn hình khi chạy ứng dụng]'
    : `[Chèn hình từ trang "${source}" trong Usecase.drawio]`;
  const dashed = { style: BorderStyle.DASHED, size: 6, color: '999999', space: 40 };
  return [
    new Paragraph({
      alignment: AlignmentType.CENTER, keepNext: true, indent: { left: 340, right: 340 }, spacing: { before: 200, after: 0, line: 2400, lineRule: 'atLeast' },
      border: { top: dashed, bottom: dashed, left: dashed, right: dashed },
      children: [new TextRun({ text: note, color: '777777', italics: true })],
    }),
    caption('Hình', title),
  ];
}

function table(rows, mode) {
  const cols = Math.max(...rows.map(r => r.length));
  rows = rows.map(r => [...r, ...Array(cols - r.length).fill('')]);
  const weights = Array.from({ length: cols }, (_, c) =>
    Math.min(55, Math.max(mode === 'noheader' && c === 0 ? 14 : 7, ...rows.map(r => (r[c] || '').replace(/<br>/g, ' ').length / (r[c].includes('<br>') ? 3 : 1)))));
  // Database design tables use fixed proportions so short type names (datetimeoffset) never wrap.
  const designTable = rows[0].join('|') === 'Field Name|Data Type|Constraint|Description';
  const ratios = designTable ? [0.24, 0.2, 0.24, 0.32] : null;
  const total = weights.reduce((a, b) => a + b, 0);
  const widths = ratios ? ratios.map(r => Math.floor(r * TEXT_WIDTH)) : weights.map(w => Math.floor((w / total) * TEXT_WIDTH));
  widths[cols - 1] += TEXT_WIDTH - widths.reduce((a, b) => a + b, 0);
  const border = mode === 'plain' ? NONE : LINEB;
  const isHeaderRow = i => mode === undefined && i === 0;
  return new Table({
    width: { size: TEXT_WIDTH, type: WidthType.DXA },
    columnWidths: widths,
    rows: rows.map((r, i) => new TableRow({
      tableHeader: isHeaderRow(i),
      cantSplit: mode !== 'noheader',
      children: r.map((cell, c) => new TableCell({
        width: { size: widths[c], type: WidthType.DXA },
        verticalAlign: VerticalAlign.CENTER,
        borders: { top: border, bottom: border, left: border, right: border },
        shading: isHeaderRow(i) ? { type: ShadingType.CLEAR, fill: 'D9E2F3', color: 'auto' }
          : (mode === 'noheader' && c === 0 ? { type: ShadingType.CLEAR, fill: 'F2F2F2', color: 'auto' } : undefined),
        margins: { top: 40, bottom: 40, left: 80, right: 80 },
        children: cell.split('<br>').map(part => new Paragraph({
          alignment: mode === 'plain' || isHeaderRow(i) ? AlignmentType.CENTER : AlignmentType.LEFT,
          spacing: { before: 0, after: 20, line: 276 },
          children: runs(part.trim(), {
            size: mode === 'plain' ? 26 : 24,
            bold: isHeaderRow(i) || (mode === 'noheader' && c === 0) || (mode === 'plain' && /^[A-ZĐÂÊÔƠƯ ]{6,}/.test(part.trim())) ? true : undefined,
          }),
        })),
      })),
    })),
  });
}

function splitRow(line) {
  return line.trim().replace(/^\|/, '').replace(/\|$/, '').split('|').map(s => s.trim());
}

const sections = { cover: [], front: [], main: [] };
let current = sections.front;
const numberingConfigs = [];
let listId = 0;
let i = 0;

while (i < lines.length) {
  const line = lines[i];
  const t = line.trim();

  if (t === '<!-- cover -->') {
    const c = [];
    i++;
    while (lines[i].trim() !== '<!-- /cover -->') { if (lines[i].trim()) c.push(lines[i].trim()); i++; }
    i++;
    const center = (text, size, bold, before = 0, after = 0) => new Paragraph({
      alignment: AlignmentType.CENTER, spacing: { before, after }, children: [new TextRun({ text, size, bold })],
    });
    const [school, faculty, k1, k2, k3, title, ...info] = c;
    const place = info.pop();
    sections.cover.push(
      center(school, 28, true, 600, 0), center(faculty, 28, true, 0, 0),
      center('---------------  ---------------', 26, false, 0, 1400),
      center(k1, 56, true, 400, 0), center(k2, 40, true, 0, 0), center(k3, 32, true, 0, 1000),
      center(title, 40, true, 0, 1400),
      ...info.map(r => new Paragraph({ indent: { left: 2268 }, spacing: { before: 0, after: 120 }, children: [new TextRun({ text: r, size: 28, bold: r.startsWith('Mã đồ án') })] })),
      center(place, 28, true, 2200, 0),
    );
    continue;
  }
  if (t === '<!-- mainmatter -->') { current = sections.main; i++; continue; }
  if (t === '<!-- pagebreak -->') { current.push(new Paragraph({ pageBreakBefore: true, children: [] })); i++; continue; }
  if (t === '<!-- toc -->' || t === '<!-- lof -->' || t === '<!-- lot -->') {
    const titleText = { '<!-- toc -->': 'MỤC LỤC', '<!-- lof -->': 'MỤC LỤC HÌNH ẢNH', '<!-- lot -->': 'MỤC LỤC BẢNG' }[t];
    current.push(new Paragraph({ alignment: AlignmentType.CENTER, pageBreakBefore: true, spacing: { after: 240 },
      children: [new TextRun({ text: titleText, bold: true, size: 28 })] }));
    current.push(t === '<!-- toc -->'
      ? new TableOfContents(titleText, { hyperlink: true, headingStyleRange: '1-3' })
      : new TableOfContents(titleText, { hyperlink: true, captionLabelIncludingNumbers: t === '<!-- lof -->' ? 'Hình' : 'Bảng' }));
    i++; continue;
  }
  if (/^<!--/.test(t)) { i++; continue; }

  const h = line.match(/^(#{1,4}) (.*)$/);
  if (h) {
    const level = h[1].length;
    const heading = [HeadingLevel.HEADING_1, HeadingLevel.HEADING_2, HeadingLevel.HEADING_3, HeadingLevel.HEADING_4][level - 1];
    current.push(new Paragraph({ heading, pageBreakBefore: level === 1, children: [new TextRun(h[2].trim())] }));
    i++; continue;
  }

  const directive = t.match(/^!(cb|c|rb|r|p) (.*)$/);
  if (directive) {
    const [, kind, text] = directive;
    const align = kind.startsWith('c') ? AlignmentType.CENTER : kind.startsWith('r') ? AlignmentType.RIGHT : AlignmentType.LEFT;
    current.push(kind === 'cb'
      ? new Paragraph({ alignment: align, spacing: { before: 120, after: 120 }, children: [new TextRun({ text, bold: true, size: 28 })] })
      : aligned(text, align, kind.endsWith('b')));
    i++; continue;
  }

  if (t.startsWith('^')) {
    const m = t.slice(1).match(/^(Bảng|Hình):\s*(.*)$/);
    current.push(m ? caption(m[1], m[2]) : aligned(t.slice(1), AlignmentType.CENTER));
    i++; continue;
  }

  const fig = t.match(/^\[\[Hình:\s*(.+?)\s*\|\s*(.+?)\]\]$/);
  if (fig) { current.push(...figure(fig[1], fig[2])); i++; continue; }

  if (t.startsWith('```')) {
    i++;
    while (i < lines.length && !lines[i].trim().startsWith('```')) {
      current.push(new Paragraph({
        spacing: { before: 0, after: 0, line: 240 },
        shading: { type: ShadingType.CLEAR, fill: 'F2F2F2', color: 'auto' },
        children: [new TextRun({ text: lines[i] || ' ', font: MONO, size: 18 })],
      }));
      i++;
    }
    i++;
    current.push(new Paragraph({ spacing: { after: 120 }, children: [] }));
    continue;
  }

  if (t.startsWith('|')) {
    const rows = [];
    while (i < lines.length && lines[i].trim().startsWith('|')) {
      const cells = splitRow(lines[i]);
      if (!cells.every(c => /^:?-{2,}:?$/.test(c))) rows.push(cells);
      i++;
    }
    let mode;
    const marker = (lines[i] || '').trim().match(/^<!-- table:(\w+) -->$/);
    if (marker) { mode = marker[1]; i++; }
    current.push(table(rows, mode));
    // Captions sit directly below tables (sample layout); keep a little space otherwise.
    if (!(lines[i] || '').trim().startsWith('^')) current.push(new Paragraph({ spacing: { after: 120 }, children: [] }));
    continue;
  }

  if (/^(\s*)- /.test(line)) {
    while (i < lines.length && /^(\s*)- /.test(lines[i])) {
      const level = lines[i].match(/^(\s*)/)[1].length >= 2 ? 1 : 0;
      current.push(new Paragraph({
        numbering: { reference: 'bullets', level }, alignment: AlignmentType.JUSTIFIED,
        spacing: { before: 0, after: 60, line: LINE }, children: runs(lines[i].trim().slice(2)),
      }));
      i++;
    }
    continue;
  }

  if (/^\d+\. /.test(t)) {
    const ref = `numbers-${listId++}`;
    numberingConfigs.push({ reference: ref, levels: [{ level: 0, format: LevelFormat.DECIMAL, text: '%1.', alignment: AlignmentType.LEFT,
      style: { paragraph: { indent: { left: 567, hanging: 397 } } } }] });
    while (i < lines.length && /^\d+\. /.test(lines[i].trim())) {
      current.push(new Paragraph({ numbering: { reference: ref, level: 0 }, spacing: { before: 0, after: 60, line: LINE },
        children: runs(lines[i].trim().replace(/^\d+\. /, '')) }));
      i++;
    }
    continue;
  }

  if (t === '') { i++; continue; }
  current.push(body(t));
  i++;
}

const heading = (size, para = {}, run = {}) => ({
  run: { font: FONT, size, bold: true, ...run },
  paragraph: { spacing: { before: 240, after: 120, line: LINE }, keepNext: true, keepLines: true, ...para },
});

const runningHeader = () => new Header({ children: [new Paragraph({
  border: { bottom: { style: BorderStyle.SINGLE, size: 4, color: '000000', space: 4 } },
  children: [new TextRun({ text: headerText, size: 22, italics: true })],
})] });

const pageProps = {
  size: { width: 11906, height: 16838 },
  margin: { top: 1134, bottom: 1134, left: 1701, right: 1134, header: 567, footer: 567 },
};
const double = { style: BorderStyle.DOUBLE, size: 12, color: '000000', space: 24 };

const doc = new Document({
  creator: 'Nguyễn Xuân Bắc',
  title: 'Đồ án tốt nghiệp - Hệ thống quản lý bán hàng và kho tích hợp trợ lý AI',
  styles: {
    default: { document: { run: { font: FONT, size: BODY } } },
    paragraphStyles: [
      { id: 'Heading1', name: 'Heading 1', basedOn: 'Normal', next: 'Normal', quickFormat: true,
        ...heading(28, { alignment: AlignmentType.CENTER, spacing: { before: 0, after: 360, line: LINE }, outlineLevel: 0 }) },
      { id: 'Heading2', name: 'Heading 2', basedOn: 'Normal', next: 'Normal', quickFormat: true, ...heading(26, { outlineLevel: 1 }) },
      { id: 'Heading3', name: 'Heading 3', basedOn: 'Normal', next: 'Normal', quickFormat: true, ...heading(26, { outlineLevel: 2 }) },
      { id: 'Heading4', name: 'Heading 4', basedOn: 'Normal', next: 'Normal', quickFormat: true, ...heading(26, { outlineLevel: 3 }, { italics: true }) },
      { id: 'Caption', name: 'Caption', basedOn: 'Normal', next: 'Normal', quickFormat: true,
        run: { font: FONT, size: 24, italics: true }, paragraph: { alignment: AlignmentType.CENTER, spacing: { before: 60, after: 200 } } },
    ],
  },
  numbering: { config: [
    { reference: 'bullets', levels: [
      { level: 0, format: LevelFormat.BULLET, text: '•', alignment: AlignmentType.LEFT, style: { paragraph: { indent: { left: 567, hanging: 283 } } } },
      { level: 1, format: LevelFormat.BULLET, text: '–', alignment: AlignmentType.LEFT, style: { paragraph: { indent: { left: 1134, hanging: 283 } } } },
    ] },
    ...numberingConfigs,
  ] },
  features: { updateFields: true },
  sections: [
    { properties: { page: { ...pageProps, borders: { pageBorderTop: double, pageBorderBottom: double, pageBorderLeft: double, pageBorderRight: double } } },
      children: sections.cover },
    { properties: { page: pageProps }, headers: { default: runningHeader() }, children: sections.front },
    { properties: { page: { ...pageProps, pageNumbers: { start: 1, formatType: NumberFormat.DECIMAL } } },
      headers: { default: runningHeader() },
      footers: { default: new Footer({ children: [new Paragraph({ alignment: AlignmentType.CENTER, children: [new TextRun({ children: [PageNumber.CURRENT], size: 24 })] })] }) },
      children: sections.main },
  ],
});

Packer.toBuffer(doc).then(buf => {
  fs.writeFileSync(output, buf);
  const count = (re) => lines.filter(l => re.test(l.trim())).length;
  console.log('written', output, buf.length, 'bytes;', 'figures', count(/^\[\[Hình:/), 'tables', count(/^\^Bảng:/),
    'sections', sections.cover.length, sections.front.length, sections.main.length);
});
