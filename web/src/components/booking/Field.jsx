import { eyebrowClass } from './styles'

export default function Field({ label, htmlFor, children }) {
  return (
    <div>
      <label htmlFor={htmlFor} className={eyebrowClass}>{label}</label>
      <div className="mt-2">{children}</div>
    </div>
  )
}
