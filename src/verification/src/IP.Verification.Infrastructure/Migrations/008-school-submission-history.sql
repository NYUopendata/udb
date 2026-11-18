-- Unknown legacy history must not grant pre-upload write eligibility.
-- New initialization explicitly sets 0; a future successful submission sets 1 transactionally.
-- Signature invalidation, unlock and applicability changes must never reset this lifetime fact.
ALTER TABLE verification.SchoolVerification ADD HasSubmittedSignature bit NULL;
