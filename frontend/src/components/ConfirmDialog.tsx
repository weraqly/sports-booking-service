import type { ReactNode } from 'react'
import { useAction } from '../lib/useAction'
import { ErrorMessage } from './Feedback'
import { Modal } from './Modal'

interface ConfirmDialogProps {
  title: string
  children: ReactNode
  confirmLabel: string
  danger?: boolean
  onConfirm: () => Promise<unknown>
  onClose: () => void
  onDone?: () => void
}

export function ConfirmDialog({ title, children, confirmLabel, danger, onConfirm, onClose, onDone }: ConfirmDialogProps) {
  const action = useAction()

  const confirm = async () => {
    if (await action.run(onConfirm)) {
      onDone?.()
      onClose()
    }
  }

  return (
    <Modal title={title} onClose={onClose}>
      {action.error && <ErrorMessage message={action.error} />}
      <div>{children}</div>
      <div className="form-actions">
        <button type="button" className="button button-ghost" onClick={onClose} disabled={action.busy}>
          Скасувати
        </button>
        <button type="button" className={`button${danger ? ' button-danger' : ''}`} onClick={confirm} disabled={action.busy}>
          {confirmLabel}
        </button>
      </div>
    </Modal>
  )
}
