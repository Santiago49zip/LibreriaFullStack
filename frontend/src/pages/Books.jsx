import { useEffect, useState } from "react";
import { api } from "../services/api";

export default function Books() {
  const [books, setBooks] = useState([]);
  const [authors, setAuthors] = useState([]);

  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");

  const [title, setTitle] = useState("");
  const [pages, setPages] = useState("");
  const [authorId, setAuthorId] = useState("");

  const [editingId, setEditingId] = useState(null);
  const [file, setFile] = useState(null);

  const [filterAuthor, setFilterAuthor] = useState("");

  const fetchData = async () => {
    try {
      setLoading(true);

      const [booksRes, authorsRes] = await Promise.all([
        api.get("/Books/List"),
        api.get("/Author/List")
      ]);

      setBooks(booksRes.data);
      setAuthors(authorsRes.data);

    } catch {
      setError("Error cargando datos");
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchData();
  }, []);

  const createOrUpdateBook = async () => {
    if (!title || !pages || !authorId) {
      alert("Todos los campos son obligatorios");
      return;
    }

    try {
      let bookId = editingId;

      if (editingId) {
        await api.put("/Books/Update", {
          id: editingId,
          title,
          numberOfPages: Number(pages),
          authorId: Number(authorId)
        });
      } else {
        const res = await api.post("/Books/Create", {
          title,
          numberOfPages: Number(pages),
          authorId: Number(authorId)
        });

        bookId = res.data.id;
      }

      // 🔥 SUBIR IMAGEN
      if (file && bookId) {
        const formData = new FormData();
        formData.append("file", file);

        await api.post(`/Books/${bookId}/upload-cover`, formData, {
          headers: { "Content-Type": "multipart/form-data" }
        });
      }

      resetForm();
      fetchData();

    } catch {
      alert("Error guardando libro");
    }
  };

  const deleteBook = async (id) => {
    if (!confirm("¿Eliminar libro?")) return;

    try {
      await api.delete(`/Books/${id}`);
      fetchData();
    } catch {
      alert("Error eliminando libro");
    }
  };

  const startEdit = (book) => {
    setEditingId(book.id);
    setTitle(book.title);
    setPages(book.numberOfPages);
    setAuthorId(book.authorId);
  };

  const resetForm = () => {
    setEditingId(null);
    setTitle("");
    setPages("");
    setAuthorId("");
  };

  // 🔥 FILTRO
  const filteredBooks = filterAuthor
    ? books.filter(b => b.authorId === Number(filterAuthor))
    : books;

  // LOADING
  if (loading) return <p className="text-gray-500">Loading...</p>;

  // ERROR
  if (error) return <p className="text-red-500">{error}</p>;

  return (
    <div className="max-w-3xl mx-auto">
      <h1 className="text-2xl font-bold mb-4">Libros</h1>

      {/* FORM */}
      <div className="bg-gray-100 p-4 rounded mb-4">
        <input
          className="border p-2 mr-2 mb-2"
          placeholder="Título"
          value={title}
          onChange={(e) => setTitle(e.target.value)}
        />

        <input
          className="border p-2 mr-2 mb-2"
          placeholder="Páginas"
          type="number"
          value={pages}
          onChange={(e) => setPages(e.target.value)}
        />

        <input
          type="file"
          onChange={(e) => setFile(e.target.files[0])}
          className="mb-2"
        />

        <select
          className="border p-2 mb-2"
          value={authorId}
          onChange={(e) => setAuthorId(e.target.value)}
        >
          <option value="">Seleccione autor</option>
          {authors.map(a => (
            <option key={a.id} value={a.id}>
              {a.name} {a.lastName}
            </option>
          ))}
        </select>

        <br />

        <button
          onClick={createOrUpdateBook}
          className="bg-blue-500 text-white px-4 py-2 rounded mr-2"
        >
          {editingId ? "Actualizar" : "Crear"}
        </button>

        {editingId && (
          <button
            onClick={resetForm}
            className="bg-gray-400 text-white px-4 py-2 rounded"
          >
            Cancelar
          </button>
        )}
      </div>

      {/* FILTRO */}
      <div className="mb-4">
        <select
          className="border p-2"
          value={filterAuthor}
          onChange={(e) => setFilterAuthor(e.target.value)}
        >
          <option value="">Todos los autores</option>
          {authors.map(a => (
            <option key={a.id} value={a.id}>
              {a.name} {a.lastName}
            </option>
          ))}
        </select>
      </div>

      {/* EMPTY */}
      {filteredBooks.length === 0 ? (
        <p className="text-gray-500">No hay libros</p>
      ) : (
        <ul className="space-y-2">
          {filteredBooks.map(b => (
            <li
              key={b.id}
              className="flex justify-between items-center border p-2 rounded"
            >
              <span>
                {b.title} - {b.numberOfPages} páginas
                <br />

                <span className="text-sm text-gray-500">
                  {b.authorName}
                </span>

                {/* 🔥 IMAGEN */}
                {b.coverImageUrl && (
                  <img
                    src={`http://localhost:5088${b.coverImageUrl}`}
                    alt="cover"
                    className="w-16 h-20 object-cover mt-2"
                  />
                )}
              </span>

              <div className="space-x-2">
                <button
                  onClick={() => startEdit(b)}
                  className="bg-yellow-500 text-white px-2 py-1 rounded"
                >
                  Editar
                </button>

                <button
                  onClick={() => deleteBook(b.id)}
                  className="bg-red-500 text-white px-2 py-1 rounded"
                >
                  Eliminar
                </button>
              </div>
            </li>
          ))}
        </ul>
      )}
    </div>
  );
}