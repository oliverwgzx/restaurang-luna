import { useEffect, useMemo, useState, useRef } from 'react';
import { useBooking } from "../../context/BookingContext";
import { getDayAvailability } from '../bookingApi';

function formatTime(iso) {
  const d = new Date(iso);
  return `${String(d.getHours()).padStart(2,'0')}:${String(d.getMinutes()).padStart(2,'0')}`;
}

export default function SelectTimeAndTable({ onBack, onNext }) {
  const { date, guests, slots, setSlots, slotIndex, set, tableId } = useBooking();
  const [loading, setLoading] = useState(false);
  const [err, setErr] = useState(null);

  const lastQueryKey = useRef("");
  const cacheRef = useRef(new Map());

  useEffect(() => {
    if (!date || !guests) return;

    const key = `${date}|${guests}`;
    const cached = cacheRef.current.get(key);
    if (cached) {
      console.log('[SelectTimeAndTable] using cached slots', cached);
      setSlots(cached);
      set('slotIndex', -1);
      set('tableId', '');
      return;
    }

    (async () => {
      try {
        setLoading(true);
        setErr(null);
        const dto = await getDayAvailability({ date, guests });
        const newSlots = dto?.slots ?? [];
        cacheRef.current.set(key, newSlots);
        setSlots(newSlots);
        set('slotIndex', -1);
        set('tableId', '');
      } catch (e) {
        setErr(e?.message || 'Could not load availability');
      } finally {
        setLoading(false);
      }
    })();
  }, [date, guests]);

  const selectedSlot = useMemo(() => slots?.[slotIndex], [slots, slotIndex]);
  
  return (
    <div className="card shadow-lg border-0 rounded-3">
      <div className="card-header text-white" style={{ background: 'linear-gradient(135deg, #2d5016, #4a7c59)' }}>
        <h3 className="mb-0">
          <i className="bi bi-clock me-2"></i>
          Choose time and table
        </h3>
      </div>
      
      <div className="card-body">
        {loading && (
          <div className="alert alert-info border-info shadow-sm">
            <div className="d-flex align-items-center">
              <div className="spinner-border spinner-border-sm text-info me-3 flex-shrink-0"></div>
              <div>
                <strong>Loading...</strong>
                <p className="mb-0 small">Fetching available times for your date</p>
              </div>
            </div>
          </div>
        )}
        
        {err && (
          <div className="alert alert-danger border-danger shadow-sm">
            <div className="d-flex align-items-start">
              <i className="bi bi-exclamation-triangle-fill text-danger me-3 fs-4 flex-shrink-0"></i>
              <div>
                <strong>Error</strong>
                <p className="mb-0">{err}</p>
              </div>
            </div>
          </div>
        )}

        {!loading && !err && (
          <>
            {/* Time Selection */}
            <div className="mb-4">
              <div className="d-flex align-items-center mb-3">
                <i className="bi bi-clock-fill text-warning me-2 fs-5"></i>
                <label className="fw-bold mb-0">Choose time</label>
              </div>
              
              {slots.length === 0 ? (
                <div className="alert alert-light border text-muted text-center py-3">
                  <i className="bi bi-calendar-x me-2"></i>
                  No available times
                </div>
              ) : (
                <div className="d-flex flex-wrap gap-2">
                  {slots.map((slot, idx) => (
                    <button
                      key={slot.startAt}
                      type="button"
                      className={`btn btn-lg ${
                        slotIndex === idx 
                          ? 'text-white' 
                          : 'btn-outline-secondary'
                      }`}
                      style={slotIndex === idx ? { 
                        background: 'linear-gradient(135deg, #2d5016, #4a7c59)',
                        border: 'none'
                      } : {}}
                      onClick={() => { 
                        set('slotIndex', idx); 
                        set('tableId',''); 
                      }}
                    >
                      <i className="bi bi-clock me-2"></i>
                      {formatTime(slot.startAt)}
                    </button>
                  ))}
                </div>
              )}
            </div>

            {/* Table Selection */}
            <div className="mb-4">
              <div className="d-flex align-items-center mb-3">
                <i className="bi bi-table text-warning me-2 fs-5"></i>
                <label className="fw-bold mb-0">Choose table</label>
              </div>
              
              {!selectedSlot ? (
                <div className="alert alert-light border text-muted text-center py-3">
                  <i className="bi bi-arrow-up me-2"></i>
                  First choose a time above
                </div>
              ) : selectedSlot.freeTables?.length === 0 ? (
                <div className="alert alert-warning border-warning text-center py-3">
                  <i className="bi bi-exclamation-circle me-2"></i>
                  No available tables at this time
                </div>
              ) : (
                <div className="d-flex flex-wrap gap-2">
                  {selectedSlot.freeTables?.map(t => (
                    <button
                      key={t.tableId}
                      type="button"
                      className={`btn btn-lg ${
                        String(tableId) === String(t.tableId)
                          ? 'text-white'
                          : 'btn-outline-secondary'
                      }`}
                      style={String(tableId) === String(t.tableId) ? {
                        background: 'linear-gradient(135deg, #2d5016, #4a7c59)',
                        border: 'none'
                      } : {}}
                      onClick={() => set('tableId', Number(t.tableId))}
                      title={`Kapacitet: ${t.capacity} personer`}
                    >
                      <i className="bi bi-table me-2"></i>
                      {t.tableNr ?? `Bord ${t.tableId}`}
                      <span className="badge bg-secondary ms-2">{t.capacity}</span>
                    </button>
                  ))}
                </div>
              )}
            </div>

            {/* Summary Info */}
            {selectedSlot && tableId && (
              <div className="alert alert-success border-success shadow-sm">
                <div className="d-flex align-items-start">
                  <i className="bi bi-check-circle-fill text-success me-3 fs-4 flex-shrink-0"></i>
                  <div className="flex-grow-1">
                    <strong>Choosen:</strong>
                    <p className="mb-0">
                      Time: <strong>{formatTime(selectedSlot.startAt)}</strong> • 
                      Table: <strong>{selectedSlot.freeTables?.find(t => Number(t.tableId) === Number(tableId))?.tableNr}</strong>
                    </p>
                  </div>
                </div>
              </div>
            )}
          </>
        )}
      </div>

      {/* Footer with navigation buttons */}
      <div className="card-footer bg-light">
        <div className="d-flex justify-content-between gap-2">
          <button 
            className="btn btn-outline-secondary btn-lg" 
            onClick={onBack}
          >
            <i className="bi bi-arrow-left me-2"></i>
            Back
          </button>
          <button 
            className="btn btn-lg text-white" 
            style={{ background: 'linear-gradient(135deg, #2d5016, #4a7c59)' }}
            onClick={onNext} 
            disabled={slotIndex < 0 || !tableId}
          >
            Next
            <i className="bi bi-arrow-right ms-2"></i>
          </button>
        </div>
      </div>
    </div>
  );
}