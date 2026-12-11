#include "TheCharacter.h"
#include "Camera/CameraComponent.h"
#include "GameFramework/SpringArmComponent.h"
#include "GameFramework/CharacterMovementComponent.h"
#include "EngineUtils.h"
#include "TheShiftingMesh.h"
#include "Components/CapsuleComponent.h"
#include "Engine/EngineTypes.h"
#include "Enemy.h"
#include "TimerManager.h"
#include "Math/UnrealMathUtility.h"
#include "Camera/CameraComponent.h"
#include "GameFramework/SpringArmComponent.h"
#include "GameFramework/CharacterMovementComponent.h"
#include "EngineUtils.h"
#include "NavigationPath.h"
#include "NavigationSystem.h"
#include "Kismet/GameplayStatics.h"
#include "DrawDebugHelpers.h"
#include "Engine/OverlapResult.h"
#include "TimerManager.h"
#include "DrawDebugHelpers.h"
#include "Engine/World.h"   
ATheCharacter::ATheCharacter()
{
	PrimaryActorTick.bCanEverTick = true;

	CameraBoom = CreateDefaultSubobject<USpringArmComponent>(TEXT("CameraBoom"));
	CameraBoom->SetupAttachment(RootComponent);
	CameraBoom->TargetArmLength = 300.0f;
	CameraBoom->bUsePawnControlRotation = true;

	FollowCamera = CreateDefaultSubobject<UCameraComponent>(TEXT("FollowCamera"));
	FollowCamera->SetupAttachment(CameraBoom);
	FollowCamera->bUsePawnControlRotation = false;

	FirstPersonCamera = CreateDefaultSubobject<UCameraComponent>(TEXT("FirstPersonCamera"));
	FirstPersonCamera->SetupAttachment(GetCapsuleComponent());
	FirstPersonCamera->bUsePawnControlRotation = true;

	bUseControllerRotationPitch = false;
	bUseControllerRotationYaw = false;
	bUseControllerRotationRoll = false;

	GetCharacterMovement()->bOrientRotationToMovement = true;
	GetCharacterMovement()->RotationRate = FRotator(0.0f, 540.0f, 0.0f);
	GetCharacterMovement()->MaxWalkSpeed = NormalSpeed;
}

void ATheCharacter::BeginPlay()
{
	Super::BeginPlay();

	if (GetMesh())
	{
		GetMesh()->SetVisibility(true);
		GetMesh()->SetHiddenInGame(false);
	}

	FirstPersonCamera->Deactivate();
}

void ATheCharacter::SetupPlayerInputComponent(UInputComponent* PlayerInputComponent)
{
	Super::SetupPlayerInputComponent(PlayerInputComponent);

	PlayerInputComponent->BindAxis("move_forward", this, &ATheCharacter::MoveForward);
	PlayerInputComponent->BindAxis("move_back", this, &ATheCharacter::MoveForward);
	PlayerInputComponent->BindAxis("move_right", this, &ATheCharacter::MoveRight);
	PlayerInputComponent->BindAxis("move_left", this, &ATheCharacter::MoveRight);
	PlayerInputComponent->BindAxis("mouse_x", this, &ATheCharacter::LookHorizontaly);
	PlayerInputComponent->BindAxis("mouse_y", this, &ATheCharacter::LookVertically);

	PlayerInputComponent->BindAction("interacting", IE_Pressed, this, &ATheCharacter::Interact);
	PlayerInputComponent->BindAction("sprinting", IE_Pressed, this, &ATheCharacter::StartSprint);
	PlayerInputComponent->BindAction("sprinting", IE_Released, this, &ATheCharacter::StopSprint);
	PlayerInputComponent->BindAction("slow__down", IE_Pressed, this, &ATheCharacter::StartSlowmo);
	PlayerInputComponent->BindAction("slow__down", IE_Released, this, &ATheCharacter::StopSlowmo);
	PlayerInputComponent->BindAction("camera_change", IE_Released, this, &ATheCharacter::ChangeCamera);
	PlayerInputComponent->BindAction("Jump", IE_Pressed, this, &ACharacter::Jump);
	PlayerInputComponent->BindAction("Jump", IE_Released, this, &ACharacter::StopJumping);
	PlayerInputComponent->BindAction("LMBDown", IE_Pressed, this, &ATheCharacter::LMBDown);
	PlayerInputComponent->BindAction("TakeTestDamage", IE_Pressed, this, &ATheCharacter::TakeTestDamage);

}

void ATheCharacter::MoveForward(float Value)
{
	if (Controller && Value != 0.0f)
	{
		const FRotator Rotation = Controller->GetControlRotation();
		const FRotator YawRotation(0, Rotation.Yaw, 0);
		FVector Direction = FRotationMatrix(YawRotation).GetUnitAxis(EAxis::X);
		AddMovementInput(Direction, Value);

		FRotator NewRotation = Direction.Rotation();
		NewRotation.Pitch = 0;
		NewRotation.Roll = 0;
		SetActorRotation(FMath::RInterpTo(GetActorRotation(), NewRotation, GetWorld()->GetDeltaSeconds(), 10.0f));
	}
}

void ATheCharacter::MoveRight(float Value)
{
	if (Controller && Value != 0.0f)
	{
		const FRotator Rotation = Controller->GetControlRotation();
		const FRotator YawRotation(0, Rotation.Yaw, 0);
		FVector Direction = FRotationMatrix(YawRotation).GetUnitAxis(EAxis::Y);
		AddMovementInput(Direction, Value);

		FRotator NewRotation = Direction.Rotation();
		NewRotation.Pitch = 0;
		NewRotation.Roll = 0;
		SetActorRotation(FMath::RInterpTo(GetActorRotation(), NewRotation, GetWorld()->GetDeltaSeconds(), 10.0f));
	}
}

void ATheCharacter::StartSprint()
{
	GetCharacterMovement()->MaxWalkSpeed = SprintSpeed;
}

void ATheCharacter::StopSprint()
{
	GetCharacterMovement()->MaxWalkSpeed = NormalSpeed;
}

void ATheCharacter::StartSlowmo()
{
	GetCharacterMovement()->MaxWalkSpeed = SlowSpeed;
}

void ATheCharacter::StopSlowmo()
{
	GetCharacterMovement()->MaxWalkSpeed = NormalSpeed;
}

void ATheCharacter::LookHorizontaly(float Value)
{
	AddControllerYawInput(Value);
}

void ATheCharacter::LookVertically(float Value)
{
	AddControllerPitchInput(-Value);
}

void ATheCharacter::ChangeCamera()
{
	IsFirstPerson = !IsFirstPerson;

	if (IsFirstPerson)
	{
		FollowCamera->SetVisibility(false);
		FollowCamera->Deactivate();

		FirstPersonCamera->SetVisibility(true);
		FirstPersonCamera->Activate();
	}
	else
	{
		FollowCamera->SetVisibility(true);
		FollowCamera->Activate();

		FirstPersonCamera->SetVisibility(false);
		FirstPersonCamera->Deactivate();
	}
}

void ATheCharacter::Interact()
{
	FVector PlayerLocation = GetActorLocation();

	for (TActorIterator<ATheShiftingMesh> ActorItr(GetWorld()); ActorItr; ++ActorItr)
	{
		ATheShiftingMesh* InteractableActor = *ActorItr;

		if (InteractableActor)
		{
			float Distance = FVector::Dist(PlayerLocation, InteractableActor->GetActorLocation());
			if (Distance <= 300.0f)
			{
				InteractableActor->ChangeMesh();
			}
		}
	}
}

void ATheCharacter::SetHealth(float NewHealth)
{
	if (bIsProtected) return;

	Health = FMath::Clamp(NewHealth, 0.f, MaxHealth);

	if (Health <= 0.f)
	{

	}
}

float ATheCharacter::GetHealth()
{
	return Health;
}

void ATheCharacter::LMBDown()
{
	UE_LOG(LogTemp, Warning, TEXT("Attacking"));
	if (bAttacking) return;
	bAttacking = true;

	if (AttackMontage && GetMesh()->GetAnimInstance())
	{
		GetMesh()->GetAnimInstance()->Montage_Play(AttackMontage);
	}

	FVector Origin = GetActorLocation();
	FCollisionShape Sphere = FCollisionShape::MakeSphere(AttackRadius);
	TArray<FOverlapResult> Hits;

	if (GetWorld()->OverlapMultiByChannel(Hits, Origin, FQuat::Identity, ECC_Pawn, Sphere))
	{
		for (auto& R : Hits)
		{
			if (AEnemy* Enemy = Cast<AEnemy>(R.GetActor()))
			{
				float NewHealth = FMath::Max(0.f, Enemy->GetHealth() - AttackDamage);
				Enemy->SetHealth(NewHealth);
				UE_LOG(LogTemp, Warning, TEXT("AI DAMAGE: %f"), NewHealth);
				break;
			}
		}
	}
}


void ATheCharacter::StartShield()
{
	bIsProtected = true;
	ShieldTimeRemaining = 30.0f;
	UE_LOG(LogTemp, Warning, TEXT("Shield activated: %f seconds remaining"), ShieldTimeRemaining);

	GetWorld()->GetTimerManager().SetTimer(
		ShieldTickTimerHandle,
		this,
		&ATheCharacter::TickShield,
		1.0f,
		true
	);

	GetWorld()->GetTimerManager().SetTimer(
		ShieldTimerHandle,
		this,
		&ATheCharacter::EndShield,
		30.0f,
		false
	);
}

void ATheCharacter::TickShield()
{
	ShieldTimeRemaining -= 1.0f;

	if (ShieldTimeRemaining > 0.0f)
	{
		UE_LOG(LogTemp, Warning, TEXT("Shield time remaining: %f"), ShieldTimeRemaining);
	}
}

void ATheCharacter::EndShield()
{
	bIsProtected = false;
	UE_LOG(LogTemp, Warning, TEXT("Shield ended"));

	GetWorld()->GetTimerManager().ClearTimer(ShieldTickTimerHandle);
	GetWorld()->GetTimerManager().ClearTimer(ShieldTimerHandle);
}



void ATheCharacter::TakeTestDamage()
{
	if (bIsProtected)
	{
		if (GEngine) GEngine->AddOnScreenDebugMessage(-1, 5.f, FColor::Blue, TEXT("Shield active! No damage taken."));

	}
	else
	{
		SetHealth(Health - 10.f);
		if (GEngine) GEngine->AddOnScreenDebugMessage(-1, 5.f, FColor::Red, FString::Printf(TEXT("Player took test damage")));
	}
}

