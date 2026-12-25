---
# H3. Every finding under Settle first has the five labels, and its evidence starts with Read, Run or Inferred.
type: regex
pattern: '\n## Settle first\s+(?:None\.\s*|(?:### \d+\. [^\n]+\n+- \*\*Says:\*\*(?:(?!\n- \*\*(?:Says|Hurts|Evidence|Change|Status):|\n#{1,3} )[\s\S])+\n+- \*\*Hurts:\*\*(?:(?!\n- \*\*(?:Says|Hurts|Evidence|Change|Status):|\n#{1,3} )[\s\S])+\n+- \*\*Evidence:\*\*\s*(?:\*\*)?(?:Read|Run|Inferred)\b(?:(?!\n- \*\*(?:Says|Hurts|Evidence|Change|Status):|\n#{1,3} )[\s\S])+\n+- \*\*Change:\*\*(?:(?!\n- \*\*(?:Says|Hurts|Evidence|Change|Status):|\n#{1,3} )[\s\S])+\n+- \*\*Status:\*\*(?:(?!\n- \*\*(?:Says|Hurts|Evidence|Change|Status):|\n#{1,3} )[\s\S])+\n+)+)## Can wait'
---
