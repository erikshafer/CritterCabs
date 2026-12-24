---
# H1. The template's headings, in its order, and no other. An empty section says "None."
type: regex
pattern: '^(?:(?!#{1,6} )[^\n]*\n)*# Expert review: [^\n]+\n(?:(?!#{1,6} )[^\n]*\n)*## Settle first(?=\s*\n\s*(?:None\.|### 1\. ))[^\n]*\n(?:(?!#{1,2} )[^\n]*\n)*## Can wait(?=\s*\n\s*(?:None\.|- \*\*))[^\n]*\n(?:(?!#{1,6} )[^\n]*\n)*## Held up(?=\s*\n\s*(?:None\.|- ))[^\n]*\n(?:(?!#{1,6} )[^\n]*\n)*## Rails(?=\s*\n\s*- \*\*Goal:)[^\n]*\n(?:(?!#{1,6} )[^\n]*\n)*## Card(?=\s*\n\s*[^#\s])[^\n]*\n(?:(?!#{1,6} )[^\n]*\n)*## How this was checked(?=\s*\n\s*- \*\*Read:)[^\n]*(?:\n(?!#{1,6} )[^\n]*)*$'
---
