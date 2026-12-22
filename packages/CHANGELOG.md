# Changelog

## 2.1.0

Additive: no public API was removed or renamed. Some behaviour changed, as listed last.

**Added**

- `Json5Scanner.Scan` reports every syntax error in a file in one pass. Each diagnostic has a hint, a message saying how to fix it and, where it differs, the position of the fix. It recognizes missing and stray brackets and commas, characters pasted from word processors, and broken strings.
- Positions in a `Json5Document`: `GetPosition` and `GetEndPosition` on an element, `GetNamePosition` and `GetNameEndPosition` on a property, and `GetCharPositionInLine` on the document.
- Polymorphism attributes on collection and dictionary types, in the form `System.Text.Json` writes.
- `Json5NamingPolicy.PascalCase`, also for the source generator.
- A type that only a converter listed in `[Json5SourceGenerationOptions]` can handle now works with the source generator.
- `Json5WriterOptions.Pretty` and `Json5SerializerOptions.Pretty` for output laid out for people, `TrailingCommas` on the serializer options, and a copy constructor for them.

**Fixed**

- A hexadecimal literal of hundreds of millions of digits read as 0 with `GetDouble`; it is now an infinity.
- Enumerating a document after it was disposed now throws `ObjectDisposedException`.
- Source generator: nested generic types in `typeof`, names that differ only in case or between a namespace and a nested type, an attribute without its argument, a `required` member with `[JsonIgnore]`, and the order of diagnostics.

**Changed behaviour**

- Writing extension data throws `InvalidOperationException` for a name that would be read back as metadata (`$id`, `$ref` and `$values` with references preserved, and the type discriminator in a polymorphic hierarchy). It used to write a file that could not be read.
- Writing a dictionary throws `InvalidOperationException` in the same way for a string key named `$id`, `$ref` or `$values` with references preserved.

## 2.0.0

First public release: a JSON5 reader and writer, documents, editable nodes that keep comments, and a serializer with a source generator.

Version 1.x was an experimental internal design and was never published. It worked, but was too slow and its API was not as consistent as that of 2.x, which is a new library.
