using RentalMoto.Models;

namespace RentalMoto.ViewModels;

public class ContractDetailsViewModel
{
    public RentalContract Contract { get; set; } = null!;
    public List<Payment> Payments { get; set; } = new();

    // ===== KHOAN 1: TIEN COC & DICH VU THUE XE (CHI TINH DICH VU THUE) =====
    public decimal DepositAmount { get; set; }
    public decimal ServiceRentalFee { get; set; }
    public decimal ServiceLateFee { get; set; }
    public decimal ServiceTotalFee => ServiceRentalFee + ServiceLateFee;
    public bool IsServiceActual { get; set; }

    public decimal ServiceCollected { get; set; }
    public decimal ServiceRefunded { get; set; }
    public decimal ServiceNetCollected => ServiceCollected - ServiceRefunded;
    public decimal ServiceBalanceDue => Math.Max(0m, ServiceTotalFee - DepositAmount);
    public decimal ServiceBalanceRefund => Math.Max(0m, DepositAmount - ServiceTotalFee);

    // ===== KHOAN 2: TIEN TRA CHO HU HAI (TACH RIENG) =====
    public decimal DamageFee { get; set; }
    public decimal DamageCollected { get; set; }
    public bool IsDamagePaid => DamageFee > 0m && (Contract.Status == ContractStatus.COMPLETED || DamageCollected >= DamageFee);

    // ===== TONG HOP QUYET TOAN TOAN HOP DONG =====
    public decimal TotalCharge => ServiceTotalFee + DamageFee;
    public decimal NetSettlementDue => Math.Max(0m, TotalCharge - DepositAmount);
    public decimal NetSettlementRefund => Math.Max(0m, DepositAmount - TotalCharge);

    public decimal TotalPaymentsCollected { get; set; }
    public decimal TotalPaymentsRefunded { get; set; }
    public decimal TotalPaymentsNet => TotalPaymentsCollected - TotalPaymentsRefunded;
}
