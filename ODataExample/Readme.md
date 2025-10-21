

# OData -  Open Data Protocol (2013)
OData (Open Data Protocol) is a standardized protocol for building and consuming RESTful APIs. It was developed by Microsoft in 2007 and has since been adopted by various organizations for exposing and consuming data over the web. OData allows clients to query and manipulate data using standard HTTP protocols, making it easier to work with data from different sources.


## $filter

### Comparison Operators

| Operator | Description | Example |
|----------|-------------|---------|
| eq | Equal | Address/City eq 'Redmond' |
| ne | Not equal | Address/City ne 'London' |
| gt | Greater than | Price gt 20 |
| ge | Greater than or equal | Price ge 10 |
| lt | Less than | Price lt 20 |
| le | Less than or equal | Price le 100 |
| has | Has flags | Style has Sales.Color'Yellow' |
| in | Is a member of | Address/City in ('Redmond', 'London') |

### Logical Operators

| Operator | Description | Example |
|----------|-------------|---------|
| and | Logical and | Price le 200 and Price gt 3.5 |
| or | Logical or | Price le 3.5 or Price gt 200 |
| not | Logical negation | not endswith(Description,'milk') |

### Arithmetic Operators

| Operator | Description | Example |
|----------|-------------|---------|
| add | Addition | Price add 5 gt 10 |
| sub | Subtraction | Price sub 5 gt 10 |
| mul | Multiplication | Price mul 2 gt 2000 |
| div | Division | Price div 2 gt 4 |
| divby | Decimal Division | Price divby 2 gt 3.5 |
| mod | Modulo | Price mod 2 eq 0 |

### Grouping Operators

| Operator | Description | Example |
|----------|-------------|---------|
| ( ) | Precedence grouping | (Price sub 5) gt 10 |

## OData Functions

### String and Collection Functions

| Function | Description | Example |
|----------|-------------|---------|
| concat | Concatenates two strings | concat(concat(City,', '), Country) eq 'Berlin, Germany' |
| contains | Checks if a string contains a substring | contains(CompanyName,'freds') |
| endswith | Checks if a string ends with a substring | endswith(CompanyName,'Futterkiste') |
| indexof | Returns the index of a substring | indexof(CompanyName,'lfreds') eq 1 |
| length | Returns the length of a string | length(CompanyName) eq 19 |
| startswith | Checks if a string starts with a substring | startswith(CompanyName,'Alfr') |
| substring | Extracts a substring | substring(CompanyName,1) eq 'lfreds Futterkiste' |

### Collection Functions

| Function | Description | Example |
|----------|-------------|---------|
| hassubset | Checks if one collection is a subset of another | hassubset([4,1,3],[3,1]) |
| hassubsequence | Checks if one collection is a subsequence of another | hassubsequence([4,1,3,1],[1,1]) |

### String Functions

| Function | Description | Example |
|----------|-------------|---------|
| matchesPattern | Matches a string against a pattern | matchesPattern(CompanyName,'%5EA.*e') |
| tolower | Converts a string to lowercase | tolower(CompanyName) eq 'alfreds futterkiste' |
| toupper | Converts a string to uppercase | toupper(CompanyName) eq 'ALFREDS FUTTERKISTE' |
| trim | Removes leading and trailing whitespace | trim(CompanyName) eq 'Alfreds Futterkiste' |

### Date and Time Functions

| Function | Description | Example |
|----------|-------------|---------|
| day | Extracts the day component | day(StartTime) eq 8 |
| date | Extracts the date component | date(StartTime) ne date(EndTime) |
| fractionalseconds | Extracts fractional seconds | fractionalseconds(StartTime) eq 0 |
| hour | Extracts the hour component | hour(StartTime) eq 1 |
| maxdatetime | Returns the maximum DateTime value | EndTime eq maxdatetime() |
| mindatetime | Returns the minimum DateTime value | StartTime eq mindatetime() |
| minute | Extracts the minute component | minute(StartTime) eq 0 |
| month | Extracts the month component | month(StartTime) eq 12 |
| now | Returns the current DateTime | StartTime ge now() |
| second | Extracts the second component | second(StartTime) eq 0 |
| time | Extracts the time component | time(StartTime) le time(EndTime) |
| totaloffsetminutes | Returns the offset in minutes from UTC | totaloffsetminutes(StartTime) eq 60 |
| totalseconds | Returns total seconds | totalseconds(duration'PT1H') eq 3600 |
| year | Extracts the year component | year(StartTime) eq 2024 |

### Math Functions

| Function | Description | Example |
|----------|-------------|---------|
| ceiling | Returns the smallest integer >= value | ceiling(Price) eq 16 |
| floor | Returns the largest integer <= value | floor(Price) eq 15 |
| round | Rounds to the nearest integer | round(Price) eq 16 |

### Type Functions

| Function | Description | Example |
|----------|-------------|---------|
| cast | Casts an expression to a type | cast(Price, Edm.Int32) eq 15 |
| isof | Checks if an expression is of a type | isof(Product, 'Model.SpecialProduct') |



