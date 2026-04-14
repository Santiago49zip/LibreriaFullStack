import { useEffect, useState } from "react";
import { api } from "../services/api";

export default function Authors() {
  const [authors, setAuthors] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");
  
  const [name, setName] = useState("");
  const [lastName, setLastName] = useState("");
  const [country, setCountry] = useState("");

  const fetchAuthors = async () => {
    try {
      setLoading(true);
      const res = await api.get("/Author/List");
      setAuthors(res.data.items || []);
    } catch (err) {
      setError("Error cargando autores");
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchAuthors();
  }, []);

  const createAuthor = async () => {
    if (!name || !lastName) {
      alert("Nombre y apellido son obligatorios");
      return;
    }

    try {
      await api.post("/Author/Create", {
        name,
        lastName,
        country
      });

      setName("");
      setLastName("");
      setCountry("");

      fetchAuthors();
    } catch {
      alert("Error creando autor");
    }
  };

  const deleteAuthor = async (id) => {
    if (!confirm("¿Eliminar autor?")) return;

    try {
      await api.delete(`/Author/${id}`);
      fetchAuthors();
    } catch {
      alert("Error eliminando autor");
    }
  };

  // 🔄 LOADING
  if (loading) return <p className="text-gray-500">Loading...</p>;

  // ❌ ERROR
  if (error) return <p className="text-red-500">{error}</p>;

  // 📭 EMPTY
  if (authors.length === 0)
    return <p className="text-gray-500">No hay autores</p>;

  return (
    <div className="max-w-2xl mx-auto">
      <h1 className="text-2xl font-bold mb-4">Autores</h1>

      {/* FORM */}
      <div className="bg-gray-100 p-4 rounded mb-4">
        <input
          className="border p-2 mr-2 mb-2"
          placeholder="Nombre"
          value={name}
          onChange={(e) => setName(e.target.value)}
        />
        <input
          className="border p-2 mr-2 mb-2"
          placeholder="Apellido"
          value={lastName}
          onChange={(e) => setLastName(e.target.value)}
        />
        <input
          className="border p-2 mb-2"
          placeholder="País"
          value={country}
          onChange={(e) => setCountry(e.target.value)}
        />

        <br />

        <button
          onClick={createAuthor}
          className="bg-blue-500 text-white px-4 py-2 rounded"
        >
          Crear
        </button>
      </div>

      {/* LISTA */}
      <ul className="space-y-2">
        {authors.map((a) => (
          <li
            key={a.id}
            className="flex justify-between items-center border p-2 rounded"
          >
            <span>
              {a.name} {a.lastName} ({a.country})
            </span>

            <button
              onClick={() => deleteAuthor(a.id)}
              className="bg-red-500 text-white px-2 py-1 rounded"
            >
              Eliminar
            </button>
          </li>
        ))}
      </ul>
    </div>
  );
}