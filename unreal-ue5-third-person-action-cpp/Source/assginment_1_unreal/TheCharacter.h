#pragma once

#include "CoreMinimal.h"
#include "GameFramework/Character.h"
#include "TheCharacter.generated.h"

UCLASS()
class ASSGINMENT_1_UNREAL_API ATheCharacter : public ACharacter
{
	GENERATED_BODY()

public:
	ATheCharacter();

protected:
	virtual void BeginPlay() override;

public:
	virtual void SetupPlayerInputComponent(class UInputComponent* PlayerInputComponent) override;

	void MoveForward(float Value);
	void MoveRight(float Value);
	void StartSprint();
	void StopSprint();
	void StartSlowmo();
	void StopSlowmo();
	void ChangeCamera();

	void LMBDown();

	void LookHorizontaly(float Value);
	void LookVertically(float Value);

	void Interact();

	UPROPERTY(EditAnywhere, BlueprintReadWrite, Category = "Health")
	float MaxHealth = 100.f;

	UPROPERTY(EditAnywhere, BlueprintReadWrite, Category = "Health")
	float Health = 100.f;

	UPROPERTY(BlueprintReadWrite, Category = "Health")
	bool bIsProtected = false;

	UFUNCTION(BlueprintCallable, Category = "Health")
	void SetHealth(float NewHealth);

	float GetHealth();

	UPROPERTY(VisibleAnywhere, BlueprintReadOnly, Category = Camera, meta = (AllowPrivateAccess = "true"))
	class USpringArmComponent* CameraBoom;

	UPROPERTY(VisibleAnywhere, BlueprintReadOnly, Category = Camera, meta = (AllowPrivateAccess = "true"))
	class UCameraComponent* FollowCamera;

	UPROPERTY(VisibleAnywhere, BlueprintReadOnly, Category = Camera, meta = (AllowPrivateAccess = "true"))
	class UCameraComponent* FirstPersonCamera;

	bool IsFirstPerson = false;

	UPROPERTY(EditAnywhere, Category = "Movement")
	float NormalSpeed = 250.f;

	UPROPERTY(EditAnywhere, Category = "Movement")
	float SprintSpeed = 500.f;

	UPROPERTY(EditAnywhere, Category = "Movement")
	float SlowSpeed = 50.f;

	UPROPERTY(EditAnywhere, Category = "Combat")
	float AttackRadius = 200.f;

	UPROPERTY(EditAnywhere, Category = "Combat")
	float AttackDamage = 10.f;

	UPROPERTY(EditDefaultsOnly, BlueprintReadOnly, Category = "Anims")
	class UAnimMontage* AttackMontage;

	UPROPERTY(EditDefaultsOnly, BlueprintReadWrite, Category = "Anims")
	bool bAttacking = false;


	void StartShield();
	void TickShield();
	void EndShield();

	FTimerHandle ShieldTickTimerHandle;
	FTimerHandle ShieldTimerHandle;

	float ShieldTimeRemaining = 0.0f;

	UFUNCTION()
	void TakeTestDamage();
};
