"""Manual testing of parts 1 + 2. Run from ai_service:

    python -m database.cli add path/to/file.pdf
    python -m database.cli list
    python -m database.cli search "question"
    python -m database.cli delete <document_id>
"""
import sys
from pathlib import Path
from uuid import NAMESPACE_URL, UUID, uuid5

from database.vector_store import VectorStore
from document_processing.document_loader import process_document


def main(args: list[str]) -> None:
    store = VectorStore()
    match args:
        case ["add", path]:
            file = Path(path)
            # same file name -> same id, so adding it again replaces the old version
            document_id = uuid5(NAMESPACE_URL, file.name)
            processed = process_document(file.read_bytes(), file.name, document_id)
            print(f"Indexed {store.index_document(document_id, processed.chunks)} chunks, id {document_id}")
        case ["list"]:
            for d in store.list_documents():
                print(d.id, d.filename, f"{d.chunk_count} chunks")
        case ["search", question]:
            for r in store.search(question, top_k=3):
                print(f"\n[{r.score:.3f}] {r.metadata.get('filename')}\n{r.content[:300]}")
        case ["delete", document_id]:
            print("Deleted" if store.delete_embeddings(UUID(document_id)) else "Not found")
        case _:
            print(__doc__)


if __name__ == "__main__":
    sys.stdout.reconfigure(encoding="utf-8")
    main(sys.argv[1:])