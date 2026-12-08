import { useEffect, useState } from "react";
import  { useBooking } from "../../context/BookingContext";
import { getAvailableTables } from "../bookingApi";

export default function SelectTable({ onNext, onBack }) {
    const { date, time, guests, tables, tableId, setTables, set } = useBooking();
    const [loading, setLoading] = useState(false);
    const [error, setError] = useState(null);

    useEffect(() => {
        let stop = false;
        (async () => {
            try {
                setLoading(true); setError(null);
                const data = await getAvailableTables({date, time, guests});
                if (!stop) setTables(data);
            } catch (e) {
                if (!stop) setError(e.message || 'Failed to load tables');
            } finally {
                if (!stop) setLoading(false);
            }
        })();
        return () => { stop = true;};
        }, [date, time, guests, setTables]);

        return (
            <div>
                {loading && <p> Loading available tables...</p>}
                {error && <p className="text-danger"> {error}</p>}

                <div className="d-flex flex-wrap gap-2">
                    {(!loading && !error && tables.length === 0) && <p>No tables available</p>}
                    {tables.map(t => (
                        <button key={t.tableId} className={tableId===t.tableId ? 'btn btn-primary' : 'btn btn-outline-secondary'}
                        onClick={() => set ('tableId', t.tableId)}>
                            Table {t.tableNr} • {t.capacity} Seats
                            </button>
                    ))}
                </div>

                <div className="d-flex justify-content-between mt-3">
                    <button onClick={onBack}> Previous</button>
                    <button className="btn btn-primary" onClick={onNext} disabled={!tableId}> Next</button>
                </div>
            </div>
        );
}