#pragma once

#include "CoreMinimal.h"
#include "GameFramework/Character.h"
#include "Enemy.generated.h"

// Forward declaration
class AEnemyController;
class USphereComponent;
class ATheCharacter;
class UBehaviorTree;

UCLASS()
class ASSGINMENT_1_UNREAL_API AEnemy : public ACharacter
{
    GENERATED_BODY()

public:
    // Sets default values for this character's properties
    AEnemy();

protected:
    // Called when the game starts or when spawned
    virtual void BeginPlay() override;

public:
    // Called every frame
    virtual void Tick(float DeltaTime) override;

    // Called to bind functionality to input
    virtual void SetupPlayerInputComponent(class UInputComponent* PlayerInputComponent) override;

    void UpdatePath();

    UFUNCTION(BlueprintCallable)
    void SetIsAccelerating(bool bAccelerating);

    UFUNCTION(BlueprintCallable)
    void AttackPlayer();

    UFUNCTION()
    void AgrosphereBeginOverlap(UPrimitiveComponent* OverlappedComponent, AActor* OtherActor, UPrimitiveComponent* OtherComp,
        int32 OtherBodyIndex, bool bFromSweep, const FHitResult& SweepResult);

    UFUNCTION()
    void AgrosphereEndOverlap(UPrimitiveComponent* OverlappedComponent, AActor* OtherActor, UPrimitiveComponent* OtherComp,
        int32 OtherBodyIndex);

    UFUNCTION()
    void AttackSphereBeginOverlap(UPrimitiveComponent* OverlappedComponent, AActor* OtherActor, UPrimitiveComponent* OtherComp,
        int32 OtherBodyIndex, bool bFromSweep, const FHitResult& SweepResult);

    UFUNCTION()
    void AttackSphereEndOverlap(UPrimitiveComponent* OverlappedComponent, AActor* OtherActor, UPrimitiveComponent* OtherComp,
        int32 OtherBodyIndex);

    UPROPERTY(EditAnywhere, Category = "BehaviorTree")
    UBehaviorTree* BehaviorTree;

    UPROPERTY(EditAnywhere, Category = "BehaviorTree", Meta = (MakeEditWidget = true))
    FVector PatrolPoint1;

    UPROPERTY(EditAnywhere, Category = "BehaviorTree", Meta = (MakeEditWidget = true))
    FVector PatrolPoint2;

    UPROPERTY(EditAnywhere, Category = "BehaviorTree", Meta = (MakeEditWidget = true))
    FVector PatrolPoint3;

    UPROPERTY(EditAnywhere, Category = "BehaviorTree", Meta = (MakeEditWidget = true))
    FVector PatrolPoint4;

    UPROPERTY(VisibleAnywhere, Category = "BehaviorTree")
    USphereComponent* Agrosphere;

    UPROPERTY(VisibleAnywhere, Category = "BehaviorTree")
    USphereComponent* AttackSphere;

    UPROPERTY(BlueprintReadWrite, Category = "Target")
    ATheCharacter* MainChar;

    UPROPERTY(BlueprintReadWrite, Category = "Target")
    bool InAttackRange;

    UPROPERTY(BlueprintReadOnly)
    bool bIsAccelerating;

    UPROPERTY(EditAnywhere, BlueprintReadWrite, Category = "Health")
    float MaxHealth = 100.f;

    UPROPERTY(EditAnywhere, BlueprintReadWrite, Category = "Health")
    float Health = 100.f;

    UFUNCTION(BlueprintCallable, Category = "Health")
    void SetHealth(float NewHealth);

    float GetHealth();

private:

};
