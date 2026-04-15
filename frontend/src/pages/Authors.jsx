import { useEffect, useState } from "react";
import { api } from "../services/api";

export default function Authors() {
  const [authors, setAuthors] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");

  const [name, setName] = useState("");
  const [lastName, setLastName] = useState("");
  const [country, setCountry] = useState("");

  // 🔥 NUEVO
  const [editingId, setEditingId] = useState(null);

  const fetchAuthors = async () => {
    try {
      setLoading(true);
      const res = await api.get("/Author/List");
      setAuthors(res.data);
    } catch (err) {
      setError("Error cargando autores");
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchAuthors();
  }, []);

  // 🔥 CREATE + UPDATE
  const saveAuthor = async () => {
    if (!name || !lastName) {
      alert("Nombre y apellido son obligatorios");
      return;
    }

    try {
      if (editingId) {
        // ✏️ UPDATE
        await api.put("/Author/Update", {
          id: editingId,
          name,
          lastName,
          country
        });
      } else {
        // ➕ CREATE
        await api.post("/Author/Create", {
          name,
          lastName,
          country
        });
      }

      resetForm();
      fetchAuthors();
    } catch {
      alert("Error guardando autor");
    }
  };

  // 🔥 CARGAR DATOS EN FORM
  const editAuthor = (a) => {
    setEditingId(a.id);
    setName(a.name);
    setLastName(a.lastName);
    setCountry(a.country || "");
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

  // 🔥 RESET FORM
  const resetForm = () => {
    setEditingId(null);
    setName("");
    setLastName("");
    setCountry("");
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
          onClick={saveAuthor}
          className="bg-blue-500 text-white px-4 py-2 rounded mr-2"
        >
          {editingId ? "Actualizar" : "Crear"}
        </button>

        {/* 🔥 BOTÓN CANCELAR */}
        {editingId && (
          <button
            onClick={resetForm}
            className="bg-gray-400 text-white px-4 py-2 rounded"
          >
            Cancelar
          </button>
        )}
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

            <div className="space-x-2">
              {/* 🔥 BOTÓN EDITAR */}
              <button
                onClick={() => editAuthor(a)}
                className="bg-yellow-500 text-white px-2 py-1 rounded"
              >
                Editar
              </button>

              <button
                onClick={() => deleteAuthor(a.id)}
                className="bg-red-500 text-white px-2 py-1 rounded"
              >
                Eliminar
              </button>
            </div>
          </li>
        ))}
      </ul>
    </div>
  );
}