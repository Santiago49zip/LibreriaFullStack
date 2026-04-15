import { useEffect, useState } from "react";
import { api } from "../services/api";

export default function Loans() {
  const [loans, setLoans] = useState([]);
  const [books, setBooks] = useState([]);

  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");

  const [bookId, setBookId] = useState("");
  const [userName, setUserName] = useState("");

  const [showReturned, setShowReturned] = useState(false);

  const fetchData = async () => {
    try {
      setLoading(true);

      const [loansRes, booksRes] = await Promise.all([
        api.get("/Loans/List"),
        api.get("/Books/List")
      ]);

      // 🔥 FIX CLAVE
      setLoans(loansRes.data || []);
      setBooks(booksRes.data || []);

    } catch {
      setError("Error cargando datos");
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchData();
  }, []);

  const createLoan = async () => {
    if (!bookId || !userName) {
      alert("Todos los campos son obligatorios");
      return;
    }

    try {
      await api.post("/Loans/Create", {
        bookId: Number(bookId),
        userName
      });

      setBookId("");
      setUserName("");

      fetchData();
    } catch {
      alert("Error creando préstamo");
    }
  };

  const returnLoan = async (id) => {
    if (!confirm("¿Marcar como devuelto?")) return;

    try {
      await api.post(`/Loans/${id}/return`);
      fetchData();
    } catch {
      alert("Error devolviendo libro");
    }
  };

  // 🔍 FILTRO
  const filteredLoans = loans.filter(l =>
    showReturned ? l.isReturned : !l.isReturned
  );

  // 🧠 helper para nombre del libro
  const getBookName = (loan) => {
    if (loan.book?.title) return loan.book.title;

    const book = books.find(b => b.id === loan.bookId);
    return book ? book.title : `Libro #${loan.bookId}`;
  };

  // LOADING
  if (loading) return <p className="text-gray-500">Loading...</p>;

  // ERROR
  if (error) return <p className="text-red-500">{error}</p>;

  return (
    <div className="max-w-3xl mx-auto">
      <h1 className="text-2xl font-bold mb-4">Préstamos</h1>

      {/* FORM */}
      <div className="bg-gray-100 p-4 rounded mb-4">
        <select
          className="border p-2 mr-2 mb-2"
          value={bookId}
          onChange={(e) => setBookId(e.target.value)}
        >
          <option value="">Seleccione libro</option>
          {books.map(b => (
            <option key={b.id} value={b.id}>
              {b.title}
            </option>
          ))}
        </select>

        <input
          className="border p-2 mb-2"
          placeholder="Usuario"
          value={userName}
          onChange={(e) => setUserName(e.target.value)}
        />

        <br />

        <button
          onClick={createLoan}
          className="bg-blue-500 text-white px-4 py-2 rounded"
        >
          Crear préstamo
        </button>
      </div>

      {/* FILTRO */}
      <div className="mb-4">
        <button
          onClick={() => setShowReturned(false)}
          className={`mr-2 px-3 py-1 rounded ${
            !showReturned ? "bg-blue-500 text-white" : "bg-gray-200"
          }`}
        >
          Activos
        </button>

        <button
          onClick={() => setShowReturned(true)}
          className={`px-3 py-1 rounded ${
            showReturned ? "bg-blue-500 text-white" : "bg-gray-200"
          }`}
        >
          Devueltos
        </button>
      </div>

      {/* EMPTY */}
      {filteredLoans.length === 0 && (
        <p className="text-gray-500">No hay préstamos</p>
      )}

      {/* LISTA */}
      <ul className="space-y-2">
        {filteredLoans.map(l => (
          <li
            key={l.id}
            className="border p-2 rounded flex justify-between items-center"
          >
            <div>
              <p className="font-semibold">
                {getBookName(l)}
              </p>

              <p className="text-sm text-gray-500">
                Usuario: {l.userName}
              </p>

              <p className="text-sm">
                Estado:{" "}
                <span className={l.isReturned ? "text-gray-500" : "text-green-600"}>
                  {l.isReturned ? "Devuelto" : "Activo"}
                </span>
              </p>
            </div>

            {!l.isReturned && (
              <button
                onClick={() => returnLoan(l.id)}
                className="bg-green-500 text-white px-3 py-1 rounded"
              >
                Devolver
              </button>
            )}
          </li>
        ))}
      </ul>
    </div>
  );
}