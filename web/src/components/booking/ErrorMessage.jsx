export default function ErrorMessage({ children }) {
  return (
    <div role="alert" className="border-l border-brass py-1 pl-5">
      {children}
    </div>
  )
}
