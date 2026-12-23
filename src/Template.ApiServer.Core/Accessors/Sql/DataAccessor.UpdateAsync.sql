UPDATE
    Data
SET
    Name = /*@ name */'',
    Value = /*@ value */0,
    Version = Version + 1
WHERE
    Id = /*@ id */0
/*% if (IsNotNull(version)) { */
    AND Version = /*@ version */0
/*% } */
RETURNING
    Version
